param(
    [Parameter(Mandatory = $true)]
    [string]$BaseUrl,

    [Parameter(Mandatory = $true)]
    [string]$TenantId,

    [Parameter(Mandatory = $true)]
    [string]$SearchTerm,

    [Parameter(Mandatory = $false)]
    [string]$AccessToken = '',

    [Parameter(Mandatory = $false)]
    [switch]$AutoToken,

    [Parameter(Mandatory = $false)]
    [string]$AccessTokensFile = '',

    [Parameter(Mandatory = $false)]
    [string]$PeakRate = '',

    [Parameter(Mandatory = $false)]
    [switch]$RegenerateTokens,

    [Parameter(Mandatory = $false)]
    [int]$TokenCount = 60
)

$ErrorActionPreference = 'Stop'

$scriptRoot = Split-Path -Parent $MyInvocation.MyCommand.Path

$tests = @(
    @{ Name = 'search-v1'; File = Join-Path $scriptRoot 'search-v1.k6.js' },
    @{ Name = 'search-v2'; File = Join-Path $scriptRoot 'search-v2.k6.js' },
    @{ Name = 'search-v3'; File = Join-Path $scriptRoot 'search-v3.k6.js' },
    @{ Name = 'search-v4'; File = Join-Path $scriptRoot 'search-v4.k6.js' },
    @{ Name = 'search-v5'; File = Join-Path $scriptRoot 'search-v5.k6.js' },
    @{ Name = 'search-v6'; File = Join-Path $scriptRoot 'search-v6.k6.js' },
    @{ Name = 'search-v7'; File = Join-Path $scriptRoot 'search-v7.k6.js' },
    @{ Name = 'search-v8'; File = Join-Path $scriptRoot 'search-v8.k6.js' },
    @{ Name = 'search-v9'; File = Join-Path $scriptRoot 'search-v9.k6.js' }
)

$k6 = Get-Command k6 -ErrorAction SilentlyContinue
if (-not $k6) {
    throw 'k6 is not installed or not available in PATH. Install k6 first: https://k6.io/docs/get-started/installation/'
}

if ($RegenerateTokens) {
    $node = Get-Command node -ErrorAction SilentlyContinue
    if (-not $node) {
        throw 'Node.js is required for -RegenerateTokens. Install Node.js 18+ or provide -AccessTokensFile manually.'
    }

    $tokensScript = Join-Path $scriptRoot 'get-access-tokens.js'
    if (-not (Test-Path $tokensScript)) {
        throw ("Tokens script not found: {0}" -f $tokensScript)
    }

    $tokensOutFile = if ($AccessTokensFile) { $AccessTokensFile } else { Join-Path $scriptRoot 'results\tokens.json' }

    if ($PeakRate) {
        $recommendedCount = [Math]::Ceiling([double]$PeakRate / 1.67)
        if ($TokenCount -lt $recommendedCount) {
            $warningFormat = 'TokenCount={0} may be too small for PeakRate={1} (recommend >= {2} tokens, ~1.67 req/s/token before the per-user rate limiter kicks in).'
            Write-Warning ($warningFormat -f $TokenCount, $PeakRate, $recommendedCount)
        }
    }

    Write-Host ("Regenerating {0} access token(s) (dev tokens expire ~60 min after generation)..." -f $TokenCount) -ForegroundColor Cyan

    $printedPath = & node $tokensScript --baseUrl $BaseUrl --count $TokenCount --out $tokensOutFile
    if ($LASTEXITCODE -ne 0) {
        throw ("Failed to regenerate access tokens. get-access-tokens.js exited with code {0}." -f $LASTEXITCODE)
    }

    $AccessTokensFile = ($printedPath | Select-Object -Last 1).Trim()
    Write-Host ("Generated token pool: {0}" -f $AccessTokensFile) -ForegroundColor Green
}

if (-not $AccessToken -and $AutoToken) {
    $node = Get-Command node -ErrorAction SilentlyContinue
    if (-not $node) {
        throw 'Node.js is required for -AutoToken mode. Install Node.js 18+ or provide -AccessToken manually.'
    }

    $tokenScript = Join-Path $scriptRoot 'get-access-token.js'
    if (-not (Test-Path $tokenScript)) {
        throw ("Token script not found: {0}" -f $tokenScript)
    }

    Write-Host 'Generating access token from /users/register and /users/login...' -ForegroundColor Cyan

    $authJson = & node $tokenScript --baseUrl $BaseUrl
    if ($LASTEXITCODE -ne 0) {
        throw ("Failed to generate access token. get-access-token.js exited with code {0}." -f $LASTEXITCODE)
    }

    $auth = $authJson | ConvertFrom-Json
    $AccessToken = $auth.accessToken

    if (-not $AccessToken) {
        throw 'Auto token mode did not return an access token.'
    }

    Write-Host ("Created test user: {0}" -f $auth.email) -ForegroundColor Green
}

if (-not $AccessToken -and -not $AccessTokensFile) {
    throw ('Access token(s) required. Provide -RegenerateTokens (recommended — generates a fresh pool right ' +
        'before the run), -AccessTokensFile <path from get-access-tokens.js>, or -AccessToken <jwt> / ' +
        '-AutoToken for a single-user smoke test.')
}

$timestamp = Get-Date -Format 'yyyyMMdd-HHmmss'
$outDir = Join-Path $scriptRoot "results\$timestamp"
New-Item -ItemType Directory -Path $outDir -Force | Out-Null

$runResults = @()

Write-Host "Running search endpoint load tests..." -ForegroundColor Cyan
Write-Host "BaseUrl: $BaseUrl"
Write-Host "TenantId: $TenantId"
Write-Host "SearchTerm: $SearchTerm"
Write-Host ("Token source: {0}" -f $(if ($RegenerateTokens) { 'freshly regenerated' } elseif ($AutoToken) { 'generated' } else { 'provided' }))
Write-Host "Results: $outDir"
Write-Host ''

foreach ($test in $tests) {
    $summaryPath = Join-Path $outDir ("{0}-summary.json" -f $test.Name)

    Write-Host ("=== {0} ===" -f $test.Name) -ForegroundColor Yellow

    $args = @(
        'run',
        '-e', "BASE_URL=$BaseUrl",
        '-e', "TENANT_ID=$TenantId",
        '-e', "SEARCH_TERM=$SearchTerm"
    )

    if ($AccessTokensFile) {
        $args += @('-e', "ACCESS_TOKENS_FILE=$AccessTokensFile")
    }
    elseif ($AccessToken) {
        $args += @('-e', "ACCESS_TOKEN=$AccessToken")
    }

    if ($PeakRate) {
        $args += @('-e', "PEAK_RATE=$PeakRate")
    }

    $args += @(
        '--summary-export', $summaryPath,
        $test.File
    )

    & k6 @args
    $exitCode = $LASTEXITCODE
    $thresholdBreached = $exitCode -eq 99

    if ($exitCode -ne 0 -and -not $thresholdBreached) {
        throw ("k6 run failed for {0} with exit code {1}." -f $test.Name, $LASTEXITCODE)
    }

    $runResults += [PSCustomObject]@{
        Endpoint = $test.Name
        ExitCode = $exitCode
        ThresholdBreached = $thresholdBreached
        SummaryPath = $summaryPath
    }

    Write-Host ("Summary exported: {0}" -f $summaryPath) -ForegroundColor Green
    if ($thresholdBreached) {
        Write-Warning ("{0} crossed one or more k6 thresholds (exit code 99). Results were kept for comparison." -f $test.Name)
    }
    Write-Host ''
}

$runResultsPath = Join-Path $outDir 'run-results.json'
$runResults | ConvertTo-Json -Depth 4 | Set-Content -Path $runResultsPath -Encoding UTF8

Write-Host 'All search endpoint load tests finished successfully.' -ForegroundColor Green
Write-Host ("Open JSON summaries in {0} to compare successful_requests, success_duration, and rate_limited_requests." -f $outDir)
Write-Host ("Run metadata: {0}" -f $runResultsPath)
