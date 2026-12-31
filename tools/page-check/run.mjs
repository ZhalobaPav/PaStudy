import { spawn } from 'node:child_process';
import { existsSync, mkdirSync, mkdtempSync, openSync, readFileSync, rmSync, writeFileSync } from 'node:fs';
import { createServer } from 'node:net';
import os from 'node:os';
import path from 'node:path';
import { setTimeout as sleep } from 'node:timers/promises';
import { fileURLToPath, pathToFileURL } from 'node:url';
import { parseArgs } from 'node:util';
import { startApi } from './api.mjs';
import { openBrowser } from './browser.mjs';
import { seed } from './demo-data.mjs';
import { pages } from './pages.mjs';

const usage = `node tools/page-check/run.mjs [page ...] [--mobile] [--full] [--out <folder>]
  page      names of mockups from docs/design, all pages by default
  --mobile  also capture at 390 px
  --full    capture the whole page height`;

const { values: options, positionals: wanted } = parseArgs({
  allowPositionals: true,
  options: {
    mobile: { type: 'boolean', default: false },
    full: { type: 'boolean', default: false },
    out: { type: 'string', default: path.join(os.tmpdir(), 'pastudy-page-check') },
    help: { type: 'boolean', default: false },
  },
});
if (options.help) {
  console.log(usage);
  process.exit();
}

const knownPages = pages({ tokens: {} }).map(({ name }) => name);
const unknown = wanted.filter((name) => !knownPages.includes(name));
if (unknown.length) {
  console.error(`Unknown pages: ${unknown.join(', ')}\nKnown: ${knownPages.join(', ')}`);
  process.exit(2);
}

const root = path.resolve(path.dirname(fileURLToPath(import.meta.url)), '../..');
const webDir = path.join(root, 'src/PaStudy.Web/PaStudy.office');
const angularCli = path.join(webDir, 'node_modules/@angular/cli/bin/ng.js');
if (!existsSync(angularCli)) {
  console.error('Run "npm ci" in src/PaStudy.Web/PaStudy.office first');
  process.exit(2);
}

const freePort = () =>
  new Promise((resolve) => {
    const server = createServer().listen(0, () => {
      const { port } = server.address();
      server.close(() => resolve(port));
    });
  });

async function waitFor(url, isRunning, logFile) {
  for (const deadline = Date.now() + 90_000; Date.now() < deadline; await sleep(300)) {
    if (!isRunning()) break;
    const response = await fetch(url).catch(() => undefined);
    if (response?.ok) return;
  }
  throw new Error(`${url} did not start:\n${readFileSync(logFile, 'utf8').slice(-1500)}`);
}

function startWeb(workDir, port, apiPort) {
  const proxy = path.join(workDir, 'proxy.json');
  writeFileSync(proxy, JSON.stringify({ '/api': { target: `http://localhost:${apiPort}`, secure: false } }));
  const log = openSync(path.join(workDir, 'web.log'), 'w');
  const web = spawn(
    process.execPath,
    [angularCli, 'serve', '--configuration', 'production', '--port', String(port), '--proxy-config', proxy, '--watch=false', '--live-reload=false'],
    { cwd: webDir, stdio: ['ignore', log, log], env: { ...process.env, NG_CLI_ANALYTICS: 'false' } },
  );
  return { stop: () => web.kill(), isRunning: () => web.exitCode === null };
}

async function captureAll(browser, shots) {
  const queue = [...shots];
  const report = [];
  const worker = async () => {
    for (let shot = queue.shift(); shot; shot = queue.shift()) {
      const problems = await browser.capture(shot).catch((error) => [`capture failed: ${error.message}`]);
      report.push({ file: shot.file, problems: shot.isMockup ? [] : problems });
    }
  };
  await Promise.all(Array.from({ length: 6 }, worker));
  return report.sort((a, b) => a.file.localeCompare(b.file));
}

const workDir = mkdtempSync(path.join(os.tmpdir(), 'pastudy-page-check-'));
const cleanups = [() => rmSync(workDir, { recursive: true, force: true, maxRetries: 10, retryDelay: 200 })];
const cleanUp = async () => {
  while (cleanups.length) {
    try {
      await cleanups.pop()();
    } catch (error) {
      console.error(`Clean-up failed: ${error.message}`);
      process.exitCode = 1;
    }
  }
};
process.once('SIGINT', () => cleanUp().then(() => process.exit(130)));

try {
  const [apiPort, webPort] = [await freePort(), await freePort()];
  const web = startWeb(workDir, webPort, apiPort);
  cleanups.push(web.stop);
  const api = await startApi({ root, workDir, port: apiPort });
  cleanups.push(api.stop);
  await waitFor(`http://localhost:${apiPort}/api/Groups`, api.isRunning, path.join(workDir, 'api.log'));
  const data = await seed(api);
  await waitFor(`http://localhost:${webPort}/`, web.isRunning, path.join(workDir, 'web.log'));

  mkdirSync(options.out, { recursive: true });
  const sizes = [{ suffix: '', width: 1280, height: 800 }, ...(options.mobile ? [{ suffix: '-mobile', width: 390, height: 800 }] : [])];
  const chosen = pages(data).filter(({ name }) => !wanted.length || wanted.includes(name));
  const shots = chosen.flatMap(({ name, url, token, steps }) =>
    sizes.flatMap(({ suffix, width, height }) => {
      const shared = { width, height, fullPage: options.full };
      const file = (kind) => path.join(options.out, `${name}${suffix}.${kind}.png`);
      return [
        { ...shared, url: `http://localhost:${webPort}${url}`, token, steps, file: file('app') },
        { ...shared, url: pathToFileURL(path.join(root, `docs/design/${name}.html`)).href, file: file('mockup'), isMockup: true },
      ];
    }),
  );

  const browser = await openBrowser(workDir);
  cleanups.push(browser.close);
  for (const { file, problems } of await captureAll(browser, shots)) {
    console.log(file);
    for (const problem of problems) console.log(`  ! ${problem}`);
  }
} catch (error) {
  console.error(error.message);
  process.exitCode = 1;
} finally {
  await cleanUp();
}
