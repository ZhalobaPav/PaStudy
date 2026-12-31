import { execFileSync, spawn, spawnSync } from 'node:child_process';
import { randomBytes } from 'node:crypto';
import { openSync } from 'node:fs';
import path from 'node:path';

const server = process.env.PASTUDY_SQL_SERVER ?? 'localhost\\SQLEXPRESS';

export async function startApi({ root, workDir, port }) {
  const database = `PaStudy_PageCheck_${randomBytes(4).toString('hex')}`;
  const apiDir = path.join(root, 'src/PavStudy.API');
  const binDir = path.join(workDir, 'api');
  execFileSync('dotnet', ['build', apiDir, '-o', binDir, '-v', 'q', '-nologo', '-clp:ErrorsOnly'], { stdio: ['ignore', 'ignore', 'inherit'] });

  const log = openSync(path.join(workDir, 'api.log'), 'w');
  const process_ = spawn('dotnet', [path.join(binDir, 'PavStudy.API.dll')], {
    cwd: apiDir,
    stdio: ['ignore', log, log],
    env: {
      ...process.env,
      ASPNETCORE_ENVIRONMENT: 'Development',
      ASPNETCORE_URLS: `http://localhost:${port}`,
      RUN_MIGRATIONS: 'true',
      ConnectionStrings__PaStudyConnection: `Server=${server};Database=${database};Trusted_Connection=True;TrustServerCertificate=True;`,
    },
  });

  const sql = (query, db = database) => {
    const { status, stdout, stderr } = spawnSync(
      'sqlcmd',
      ['-S', server, '-E', '-C', '-b', '-I', '-h', '-1', '-W', '-d', db, '-Q', `SET NOCOUNT ON; ${query}`],
      { encoding: 'utf8' },
    );
    if (status !== 0) throw new Error(`sqlcmd: ${stdout}${stderr}`);
    return stdout.trim();
  };

  const stop = async () => {
    if (process_.exitCode === null) {
      const exited = new Promise((resolve) => process_.once('exit', resolve));
      process_.kill();
      await exited;
    }
    sql(
      `IF DB_ID('${database}') IS NOT NULL BEGIN ALTER DATABASE [${database}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; DROP DATABASE [${database}] END`,
      'master',
    );
  };

  const call = async (method, url, body, token) => {
    const response = await fetch(`http://localhost:${port}${url}`, {
      method,
      headers: { 'Content-Type': 'application/json', ...(token && { Authorization: `Bearer ${token}` }) },
      body: body === undefined ? undefined : JSON.stringify(body),
    });
    const text = await response.text();
    if (!response.ok) throw new Error(`${method} ${url}: ${response.status} ${text.slice(0, 300)}`);
    try {
      return JSON.parse(text);
    } catch {
      return text;
    }
  };

  return { sql, call, stop, isRunning: () => process_.exitCode === null };
}
