import { spawn } from 'node:child_process';
import { existsSync, mkdtempSync, rmSync, writeFileSync } from 'node:fs';
import path from 'node:path';
import { setTimeout as sleep } from 'node:timers/promises';

const chromePath = [
  process.env.CHROME_BIN,
  'C:/Program Files/Google/Chrome/Application/chrome.exe',
  '/usr/bin/google-chrome',
  '/Applications/Google Chrome.app/Contents/MacOS/Google Chrome',
].find((candidate) => candidate && existsSync(candidate));

const QUIET_MS = 1000;

const findOverflow = `(() => {
  const width = document.documentElement.scrollWidth;
  if (width > innerWidth) return 'horizontal scroll: ' + width + ' > ' + innerWidth;
  const outside = [...document.querySelectorAll('.modal-card, .modal-card *')].find((element) => {
    const { left, right } = element.getBoundingClientRect();
    return right > innerWidth + 1 || left < -1;
  });
  if (outside) return 'dialog content outside the screen: ' + outside.tagName + '.' + outside.className;
})()`;

export async function openBrowser(workDir) {
  if (!chromePath) throw new Error('Chrome not found, set CHROME_BIN');
  const profile = mkdtempSync(path.join(workDir, 'chrome-'));
  const chrome = spawn(chromePath, [
    '--headless=new', '--remote-debugging-port=0', `--user-data-dir=${profile}`,
    '--no-first-run', '--hide-scrollbars', '--allow-file-access-from-files', 'about:blank',
  ], { stdio: ['ignore', 'ignore', 'pipe'] });

  const endpoint = await new Promise((resolve, reject) => {
    let output = '';
    chrome.stderr.on('data', (chunk) => {
      output += chunk;
      const match = output.match(/ws:\/\/\S+/);
      if (match) resolve(match[0]);
    });
    chrome.once('exit', () => reject(new Error(`Chrome exited: ${output.slice(0, 300)}`)));
  });
  const socket = new WebSocket(endpoint);
  await new Promise((resolve) => socket.addEventListener('open', resolve, { once: true }));

  let lastId = 0;
  const pending = new Map();
  const listeners = new Map();
  socket.addEventListener('message', ({ data }) => {
    const message = JSON.parse(data);
    if (message.id) {
      const { resolve, reject } = pending.get(message.id);
      pending.delete(message.id);
      message.error ? reject(new Error(message.error.message)) : resolve(message.result);
    } else {
      listeners.get(message.sessionId)?.(message);
    }
  });
  const send = (method, params = {}, sessionId) =>
    new Promise((resolve, reject) => {
      pending.set(++lastId, { resolve, reject });
      socket.send(JSON.stringify({ id: lastId, method, params, sessionId }));
    });

  const capture = async ({ url, token, steps = [], width, height, file, fullPage }) => {
    const { browserContextId } = await send('Target.createBrowserContext');
    const { targetId } = await send('Target.createTarget', { url: 'about:blank', browserContextId });
    const { sessionId } = await send('Target.attachToTarget', { targetId, flatten: true });
    const tab = (method, params) => send(method, params, sessionId);
    const problems = new Set();
    const requests = new Set();
    let lastActivity = Date.now();

    listeners.set(sessionId, ({ method, params }) => {
      if (method === 'Network.requestWillBeSent') requests.add(params.requestId);
      if (method === 'Network.loadingFinished' || method === 'Network.loadingFailed') requests.delete(params.requestId);
      if (method.startsWith('Network.')) lastActivity = Date.now();
      if (method === 'Network.responseReceived' && params.response.status >= 400)
        problems.add(`HTTP ${params.response.status} ${new URL(params.response.url).pathname}`);
      if (method === 'Runtime.exceptionThrown')
        problems.add(`exception: ${params.exceptionDetails.exception?.description?.split('\n')[0] ?? params.exceptionDetails.text}`);
      if (method === 'Runtime.consoleAPICalled' && params.type === 'error')
        problems.add(`console: ${params.args.map((arg) => arg.value ?? arg.description?.split('\n')[0]).join(' ').slice(0, 300)}`);
    });

    const settle = async () => {
      const deadline = Date.now() + 15_000;
      await sleep(QUIET_MS);
      while (requests.size > 0 || Date.now() - lastActivity < QUIET_MS) {
        if (Date.now() > deadline) {
          problems.add('page still loading after 15 s');
          return;
        }
        await sleep(100);
      }
    };
    const evaluate = async (expression) => {
      const { result, exceptionDetails } = await tab('Runtime.evaluate', { expression, awaitPromise: true, returnByValue: true });
      const problem = exceptionDetails ? `step failed: ${exceptionDetails.exception?.description?.split('\n')[0]}` : result.value;
      if (typeof problem === 'string') problems.add(problem);
    };

    await Promise.all(['Page', 'Runtime', 'Network'].map((domain) => tab(`${domain}.enable`)));
    await tab('Emulation.setDeviceMetricsOverride', { width, height, deviceScaleFactor: 1, mobile: width < 600 });
    if (token) await tab('Page.addScriptToEvaluateOnNewDocument', { source: `localStorage.setItem('token', ${JSON.stringify(token)})` });
    await tab('Page.navigate', { url });
    await settle();
    for (const step of steps) {
      await evaluate(step);
      await settle();
    }
    await evaluate('document.fonts.ready.then(() => undefined)');
    await evaluate(findOverflow);
    const { data } = await tab('Page.captureScreenshot', { format: 'png', captureBeyondViewport: fullPage });
    writeFileSync(file, Buffer.from(data, 'base64'));
    listeners.delete(sessionId);
    await send('Target.closeTarget', { targetId });
    return [...problems];
  };

  const close = async () => {
    const exited = new Promise((resolve) => chrome.once('exit', resolve));
    send('Browser.close').catch(() => {});
    await exited;
    socket.close();
    rmSync(profile, { recursive: true, force: true, maxRetries: 10, retryDelay: 200 });
  };

  return { capture, close };
}
