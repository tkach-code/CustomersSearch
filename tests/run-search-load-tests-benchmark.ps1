param(
    [Parameter(Mandatory = $true)]
    [string]$BaseUrl,

    [Parameter(Mandatory = $true)]
    [string]$TenantId,

    [Parameter(Mandatory = $true)]
    [string]$SearchTerm,

    [Parameter(Mandatory = $false)]
    [int]$Runs = 3,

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

if ($Runs -lt 1) {
    throw 'Runs must be greater than or equal to 1.'
}

$scriptRoot = Split-Path -Parent $MyInvocation.MyCommand.Path
$orchestrator = Join-Path $scriptRoot 'run-search-load-tests.ps1'
$resultsRoot = Join-Path $scriptRoot 'results'

if (-not (Test-Path $orchestrator)) {
    throw ("Orchestrator script not found: {0}" -f $orchestrator)
}

if (-not $AccessToken -and -not $AutoToken -and -not $AccessTokensFile -and -not $RegenerateTokens) {
    throw ('Provide -RegenerateTokens (recommended — generates a fresh pool once before all runs), ' +
        '-AccessTokensFile <path from get-access-tokens.js>, -AccessToken <jwt>, or -AutoToken.')
}

if (-not (Test-Path $resultsRoot)) {
    New-Item -ItemType Directory -Path $resultsRoot -Force | Out-Null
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

function Get-Median {
    param([double[]]$Values)

    if (-not $Values -or $Values.Count -eq 0) {
        return $null
    }

    $sorted = $Values | Sort-Object
    $count = $sorted.Count
    $middle = [math]::Floor($count / 2)

    if ($count % 2 -eq 1) {
        return [double]$sorted[$middle]
    }

    return ([double]$sorted[$middle - 1] + [double]$sorted[$middle]) / 2.0
}

function Read-EndpointMetrics {
    param(
        [Parameter(Mandatory = $true)]
        [string]$SummaryPath,

        [Parameter(Mandatory = $true)]
        [int]$Run
    )

    if (-not (Test-Path $SummaryPath)) {
        throw ("Summary file not found: {0}" -f $SummaryPath)
    }

    $name = [System.IO.Path]::GetFileName($SummaryPath)
    $endpoint = $name -replace '-summary\.json$', ''

    $data = Get-Content $SummaryPath -Raw | ConvertFrom-Json

    function Get-MetricField {
        param(
            [Parameter(Mandatory = $true)]
            $Metrics,

            [Parameter(Mandatory = $true)]
            [string]$MetricName,

            [Parameter(Mandatory = $true)]
            [string]$Field,

            [Parameter(Mandatory = $false)]
            [double]$Default = 0
        )

        $metric = $Metrics.$MetricName
        if ($null -eq $metric) {
            return $Default
        }

        if ($null -ne $metric.$Field) {
            return [double]$metric.$Field
        }

        if ($null -ne $metric.values -and $null -ne $metric.values.$Field) {
            return [double]$metric.values.$Field
        }

        return $Default
    }

    $avgMs = Get-MetricField -Metrics $data.metrics -MetricName 'success_duration' -Field 'avg'
    $p95Ms = Get-MetricField -Metrics $data.metrics -MetricName 'success_duration' -Field 'p(95)'
    $p99Ms = Get-MetricField -Metrics $data.metrics -MetricName 'success_duration' -Field 'p(99)'
    $successfulCount = Get-MetricField -Metrics $data.metrics -MetricName 'successful_requests' -Field 'count'
    $rateLimitedCount = Get-MetricField -Metrics $data.metrics -MetricName 'rate_limited_requests' -Field 'count'
    $nonRateLimitedFailuresCount = Get-MetricField -Metrics $data.metrics -MetricName 'non_rate_limited_failures' -Field 'count'
    $iterationsCount = Get-MetricField -Metrics $data.metrics -MetricName 'iterations' -Field 'count'

    [PSCustomObject]@{
        Endpoint = $endpoint
        Run = $Run
        AvgMs = $avgMs
        P95Ms = $p95Ms
        P99Ms = $p99Ms
        SuccessfulRequests = $successfulCount
        RateLimitedRequests = $rateLimitedCount
        NonRateLimitedFailures = $nonRateLimitedFailuresCount
        Iterations = $iterationsCount
        SummaryPath = $SummaryPath
    }
}

$allRunMetrics = @()

for ($i = 1; $i -le $Runs; $i++) {
    Write-Host ("Starting benchmark run {0}/{1}..." -f $i, $Runs) -ForegroundColor Cyan

    $before = @{}
    Get-ChildItem -Path $resultsRoot -Directory | ForEach-Object {
        $before[$_.FullName] = $true
    }

    $invokeParams = @{
        BaseUrl = $BaseUrl
        TenantId = $TenantId
        SearchTerm = $SearchTerm
    }

    if ($AccessTokensFile) {
        $invokeParams.AccessTokensFile = $AccessTokensFile
    }
    elseif ($AccessToken) {
        $invokeParams.AccessToken = $AccessToken
    }

    if ($AutoToken) {
        $invokeParams.AutoToken = $true
    }

    if ($PeakRate) {
        $invokeParams.PeakRate = $PeakRate
    }

    try {
        & $orchestrator @invokeParams
    }
    catch {
        throw ("Orchestrator failed on run {0}. {1}" -f $i, $_.Exception.Message)
    }

    $newDirs = Get-ChildItem -Path $resultsRoot -Directory |
        Where-Object { -not $before.ContainsKey($_.FullName) } |
        Sort-Object CreationTime

    if (-not $newDirs -or $newDirs.Count -eq 0) {
        throw ("Could not determine results folder for run {0}." -f $i)
    }

    $runDir = $newDirs[-1].FullName
    Write-Host ("Run {0} results: {1}" -f $i, $runDir) -ForegroundColor Green

    $runMetrics = @(
        Read-EndpointMetrics -SummaryPath (Join-Path $runDir 'search-v1-summary.json') -Run $i
        Read-EndpointMetrics -SummaryPath (Join-Path $runDir 'search-v2-summary.json') -Run $i
        Read-EndpointMetrics -SummaryPath (Join-Path $runDir 'search-v3-summary.json') -Run $i
        Read-EndpointMetrics -SummaryPath (Join-Path $runDir 'search-v4-summary.json') -Run $i
        Read-EndpointMetrics -SummaryPath (Join-Path $runDir 'search-v5-summary.json') -Run $i
        Read-EndpointMetrics -SummaryPath (Join-Path $runDir 'search-v6-summary.json') -Run $i
        Read-EndpointMetrics -SummaryPath (Join-Path $runDir 'search-v7-summary.json') -Run $i
        Read-EndpointMetrics -SummaryPath (Join-Path $runDir 'search-v8-summary.json') -Run $i
        Read-EndpointMetrics -SummaryPath (Join-Path $runDir 'search-v9-summary.json') -Run $i
    )

    $allRunMetrics += $runMetrics
}

$summary = $allRunMetrics |
    Group-Object Endpoint |
    ForEach-Object {
        $rows = $_.Group

        [PSCustomObject]@{
            Endpoint = $_.Name
            Runs = $rows.Count
            MedianAvgMs = [math]::Round((Get-Median -Values ([double[]]($rows.AvgMs))), 2)
            MedianP95Ms = [math]::Round((Get-Median -Values ([double[]]($rows.P95Ms))), 2)
            MedianP99Ms = [math]::Round((Get-Median -Values ([double[]]($rows.P99Ms))), 2)
            MedianSuccessfulRequests = [math]::Round((Get-Median -Values ([double[]]($rows.SuccessfulRequests))), 0)
            MedianRateLimitedRequests = [math]::Round((Get-Median -Values ([double[]]($rows.RateLimitedRequests))), 0)
            MedianNonRateLimitedFailures = [math]::Round((Get-Median -Values ([double[]]($rows.NonRateLimitedFailures))), 0)
            MedianIterations = [math]::Round((Get-Median -Values ([double[]]($rows.Iterations))), 0)
        }
    } |
    Sort-Object Endpoint

$reportTimestamp = Get-Date -Format 'yyyyMMdd-HHmmss'
$reportDir = Join-Path $resultsRoot ("benchmark-{0}" -f $reportTimestamp)
New-Item -ItemType Directory -Path $reportDir -Force | Out-Null

$runCsv = Join-Path $reportDir 'all-runs.csv'
$summaryCsv = Join-Path $reportDir 'median-summary.csv'
$summaryJson = Join-Path $reportDir 'median-summary.json'

$allRunMetrics | Export-Csv -NoTypeInformation -Path $runCsv
$summary | Export-Csv -NoTypeInformation -Path $summaryCsv
$summary | ConvertTo-Json -Depth 6 | Set-Content -Path $summaryJson -Encoding UTF8

Write-Host ''
Write-Host 'Median benchmark summary by endpoint:' -ForegroundColor Yellow
$summary | Format-Table -AutoSize

Write-Host ''
Write-Host ("Detailed run metrics: {0}" -f $runCsv)
Write-Host ("Median summary CSV:   {0}" -f $summaryCsv)
Write-Host ("Median summary JSON:  {0}" -f $summaryJson)
