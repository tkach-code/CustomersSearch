const http = require('node:http');
const https = require('node:https');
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

function getBaseUrl() {
  const argIndex = process.argv.findIndex((arg) => arg === '--baseUrl');
  if (argIndex >= 0 && process.argv[argIndex + 1]) {
    return process.argv[argIndex + 1];
  }

  return process.env.BASE_URL || 'http://localhost:6000';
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

          const isOk = res.statusCode >= 200 && res.statusCode < 300;
          if (!isOk) {
            reject(
              new Error(
                `HTTP ${res.statusCode} from ${url}. Body: ${typeof body === 'string' ? body : JSON.stringify(body)}`
              )
            );
            return;
          }

          resolve(body);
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

async function main() {
  const baseUrl = getBaseUrl().replace(/\/$/, '');
  const email = randomEmail();
  const firstName = randomName('Load');
  const lastName = randomName('Test');

  await requestJson(`${baseUrl}/users/register`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      Accept: 'application/json'
    },
    body: JSON.stringify({
      email,
      firstName,
      lastName,
      password
    })
  });

  const login = await requestJson(`${baseUrl}/users/login`, {
    method: 'POST',
    headers: {
      'Content-Type': 'application/json',
      Accept: 'application/json'
    },
    body: JSON.stringify({
      email,
      password
    })
  });

  if (!login || !login.accessToken) {
    throw new Error('Login succeeded but accessToken is missing in response body.');
  }

  process.stdout.write(
    JSON.stringify(
      {
        baseUrl,
        email,
        password,
        accessToken: login.accessToken,
        refreshToken: login.refreshToken || null
      },
      null,
      2
    )
  );
}

main().catch((error) => {
  process.stderr.write(`Failed to bootstrap access token: ${error.message}\n`);
  process.exit(1);
});
