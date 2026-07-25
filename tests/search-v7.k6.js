import http from 'k6/http';
import { check } from 'k6';
import { Counter, Rate, Trend } from 'k6/metrics';

const baseUrl = __ENV.BASE_URL || 'http://localhost:6000';
const tenantId = __ENV.TENANT_ID;
const searchTerm = __ENV.SEARCH_TERM || 'adam';
const accessToken = __ENV.ACCESS_TOKEN;
const accessTokensFile = __ENV.ACCESS_TOKENS_FILE;
const successP95ThresholdMs = Number(__ENV.SUCCESS_P95_THRESHOLD_MS || 500);
const successP99ThresholdMs = Number(__ENV.SUCCESS_P99_THRESHOLD_MS || 1000);

const startRate = Number(__ENV.START_RATE || 5);
const peakRate = Number(__ENV.PEAK_RATE || 10);
const rampSteps = Math.max(1, Number(__ENV.RAMP_STEPS || 6));
const rampStepDuration = __ENV.RAMP_STEP_DURATION || '5s';
const holdDuration = __ENV.HOLD_DURATION || '20s';
const rampDownDuration = __ENV.RAMP_DOWN_DURATION || '10s';

const backendFailureRateThreshold = Number(__ENV.BACKEND_FAILURE_RATE_THRESHOLD || 0.5);
const abortDelay = __ENV.ABORT_DELAY || '10s';

if (!tenantId) {
  throw new Error('TENANT_ID is required. Example: -e TENANT_ID=acef37ac-631b-4ed3-b846-e12a7aac4cb7');
}

const tokens = accessTokensFile
  ? JSON.parse(open(accessTokensFile)).map((entry) => (typeof entry === 'string' ? entry : entry.accessToken))
  : accessToken
    ? [accessToken]
    : null;

if (!tokens || tokens.length === 0) {
  throw new Error(
    'No access tokens available. Pass -e ACCESS_TOKENS_FILE=<path from tests/get-access-tokens.js> ' +
      '(recommended for stress testing) or -e ACCESS_TOKEN=<jwt> for a single-user smoke test.'
  );
}

const endpointPath = '/customers/search-v7';
const endpointTag = 'search-v7';

const successfulRequests = new Counter('successful_requests');
const rateLimitedRequests = new Counter('rate_limited_requests');
const nonRateLimitedFailures = new Counter('non_rate_limited_failures');
const successDuration = new Trend('success_duration', true);
const backendFailureRate = new Rate('backend_failure_rate');

function isRateLimitedResponse(response) {
  if (response.status !== 429) {
    return false;
  }

  const retryAfter = response.headers['Retry-After'] || response.headers['retry-after'];
  const retryIn = response.headers['X-Retry-In'] || response.headers['x-retry-in'];
  const body = response.body || '';

  return Boolean(retryAfter || retryIn || body.includes('Too Many Requests') || body.length === 0);
}

function buildStages() {
  const stages = [];

  for (let i = 1; i <= rampSteps; i += 1) {
    const target = Math.round(startRate + ((peakRate - startRate) * i) / rampSteps);
    stages.push({ duration: rampStepDuration, target });
  }

  stages.push({ duration: holdDuration, target: peakRate });
  stages.push({ duration: rampDownDuration, target: 0 });

  return stages;
}

const maxVUs = Number(__ENV.MAX_VUS || Math.max(peakRate * 2, 50));
const preAllocatedVUs = Number(__ENV.PRE_ALLOCATED_VUS || Math.min(maxVUs, Math.max(startRate * 2, 10)));

export const options = {
  scenarios: {
    stress: {
      executor: 'ramping-arrival-rate',
      startRate,
      timeUnit: '1s',
      preAllocatedVUs,
      maxVUs,
      stages: buildStages()
    }
  },
  thresholds: {
    non_rate_limited_failures: ['count==0'],
    success_duration: [`p(95)<${successP95ThresholdMs}`, `p(99)<${successP99ThresholdMs}`],
    checks: ['rate>0.99'],
    backend_failure_rate: [
      {
        threshold: `rate<${backendFailureRateThreshold}`,
        abortOnFail: true,
        delayAbortEval: abortDelay
      }
    ]
  },
  summaryTrendStats: ['min', 'avg', 'med', 'p(90)', 'p(95)', 'p(99)', 'max', 'count']
};

export function setup() {
  const partitionCeilingPerSecond = 100 / 60;
  const safeAggregateRate = tokens.length * partitionCeilingPerSecond;

  if (peakRate > safeAggregateRate) {
    console.warn(
      `PEAK_RATE=${peakRate} req/s exceeds the ~${safeAggregateRate.toFixed(1)} req/s that ${tokens.length} ` +
        'token(s) can sustain against the 100 req/60s per-user rate limit. Expect rate_limited_requests to ' +
        'climb near the peak; generate more tokens with get-access-tokens.js to push further before that ' +
        'limiter (rather than the backend) becomes the bottleneck.'
    );
  }
}

export default function () {
  const token = tokens[(__VU + __ITER) % tokens.length];
  const url = `${baseUrl}${endpointPath}?tenantId=${encodeURIComponent(tenantId)}&searchTerm=${encodeURIComponent(searchTerm)}`;

  const headers = {
    Accept: 'application/json',
    Authorization: `Bearer ${token}`
  };

  const response = http.get(url, {
    headers,
    tags: {
      endpoint: endpointTag
    }
  });

  const isRateLimited = isRateLimitedResponse(response);

  if (response.status === 200) {
    successfulRequests.add(1);
    successDuration.add(response.timings.duration);
    backendFailureRate.add(false);
  } else if (isRateLimited) {
    rateLimitedRequests.add(1);
  } else {
    nonRateLimitedFailures.add(1);
    backendFailureRate.add(true);
  }

  check(response, {
    'status is 200 or rate limited': (r) => r.status === 200 || isRateLimitedResponse(r),
    '200 responses are json-like': (r) => {
      if (r.status !== 200) {
        return true;
      }

      const contentType = r.headers['Content-Type'] || r.headers['content-type'] || '';
      return contentType.includes('application/json');
    }
  });
}
