const http = require('node:http');
const https = require('node:https');
const fs = require('node:fs');
const path = require('node:path');
const { URL } = require('node:url');

const password = 'SecurePassword123!';

function randomPart() {
  return Math.random().toString(36).slice(2, 10);
}

function randomEmail() {
  const stamp = Date.now();
  return `loadtest-${stamp}-${randomPart()}@example.test`;
}

function randomName(prefix) {
  return `${prefix}${randomPart()}`;
}

function getArg(name, defaultValue) {
  const argIndex = process.argv.findIndex((arg) => arg === `--${name}`);
  if (argIndex >= 0 && process.argv[argIndex + 1]) {
    return process.argv[argIndex + 1];
  }

  return defaultValue;
}

function sleep(ms) {
  return new Promise((resolve) => {
    setTimeout(resolve, ms);
  });
}

async function requestJson(url, options) {
  return new Promise((resolve, reject) => {
    const requestUrl = new URL(url);
    const isHttps = requestUrl.protocol === 'https:';
    const client = isHttps ? https : http;
    const timeoutMs = 15000;

    const req = client.request(
      {
        protocol: requestUrl.protocol,
        hostname: requestUrl.hostname,
        port: requestUrl.port,
        path: `${requestUrl.pathname}${requestUrl.search}`,
        method: options.method || 'GET',
        headers: options.headers || {},
        rejectUnauthorized: process.env.INSECURE_TLS === 'true' ? false : true
      },
      (res) => {
        let raw = '';
        res.setEncoding('utf8');

        res.on('data', (chunk) => {
          raw += chunk;
        });

        res.on('end', () => {
          let body;
          try {
            body = raw ? JSON.parse(raw) : null;
          } catch {
            body = raw;
          }

          resolve({ statusCode: res.statusCode, headers: res.headers, body });
        });
      }
    );

    req.setTimeout(timeoutMs, () => {
      req.destroy(new Error(`Request timeout after ${timeoutMs}ms: ${url}`));
    });

    req.on('error', (err) => {
      reject(new Error(`Request failed for ${url}: ${err.message}`));
    });

    if (options.body) {
      req.write(options.body);
    }

    req.end();
  });
}

async function postJsonWithRetry(url, payload) {
  for (let attempt = 1; attempt <= 5; attempt += 1) {
    const response = await requestJson(url, {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        Accept: 'application/json'
      },
      body: JSON.stringify(payload)
    });

    if (response.statusCode >= 200 && response.statusCode < 300) {
      return response.body;
    }

    if (response.statusCode === 429 && attempt < 5) {
      const retryAfterSeconds = Number(response.headers['retry-after'] || 15);
      process.stderr.write(
        `  rate limited on ${url}, retrying in ${retryAfterSeconds}s (attempt ${attempt}/5)...\n`
      );
      await sleep(retryAfterSeconds * 1000);
      continue;
    }

    throw new Error(
      `HTTP ${response.statusCode} from ${url}. Body: ${
        typeof response.body === 'string' ? response.body : JSON.stringify(response.body)
      }`
    );
  }

  throw new Error(`Exhausted retries calling ${url}`);
}

async function createOneToken(baseUrl) {
  const email = randomEmail();
  const firstName = randomName('Load');
  const lastName = randomName('Test');

  await postJsonWithRetry(`${baseUrl}/users/register`, {
    email,
    firstName,
    lastName,
    password
  });

  const login = await postJsonWithRetry(`${baseUrl}/users/login`, {
    email,
    password
  });

  if (!login || !login.accessToken) {
    throw new Error(`Login succeeded but accessToken is missing in response body for ${email}.`);
  }

  return { email, accessToken: login.accessToken };
}

async function main() {
  const baseUrl = getArg('baseUrl', process.env.BASE_URL || 'http://localhost:6000').replace(/\/$/, '');
  const count = Number(getArg('count', '20'));
  const outFile = path.resolve(getArg('out', path.join('tests', 'results', 'tokens.json')));

  const authPermitLimit = Number(getArg('authPermitLimit', '1000'));
  const authWindowMs = Number(getArg('authWindowMs', '60000'));
  const batchSize = Math.max(1, Number(getArg('batchSize', String(Math.max(1, Math.floor((authPermitLimit - 1) / 2))))));

  if (!Number.isFinite(count) || count < 1) {
    throw new Error('--count must be a positive integer.');
  }

  const outDir = path.dirname(outFile);
  if (outDir && !fs.existsSync(outDir)) {
    fs.mkdirSync(outDir, { recursive: true });
  }

  process.stderr.write(
    `Generating ${count} access token(s) against ${baseUrl} (batch size ${batchSize}, ` +
      `pausing ${Math.round(authWindowMs / 1000)}s between batches)...\n`
  );

  const tokens = [];
  let batchStart = 0;

  while (batchStart < count) {
    const batchEnd = Math.min(batchStart + batchSize, count);

    for (let i = batchStart; i < batchEnd; i += 1) {
      const token = await createOneToken(baseUrl);
      tokens.push(token);
      process.stderr.write(`  [${tokens.length}/${count}] ${token.email}\n`);
    }

    batchStart = batchEnd;

    if (batchStart < count) {
      await sleep(authWindowMs);
    }
  }

  fs.writeFileSync(outFile, JSON.stringify(tokens, null, 2));
  process.stderr.write(`Wrote ${tokens.length} token(s) to ${outFile}\n`);
  process.stdout.write(`${outFile}\n`);
}

main().catch((error) => {
  process.stderr.write(`Failed to bootstrap access tokens: ${error.message}\n`);
  process.exit(1);
});
