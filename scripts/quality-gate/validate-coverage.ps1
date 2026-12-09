param(
    [Parameter(Mandatory = $true)]
    [string] $SummaryPath,

    [Parameter(Mandatory = $true)]
    [string] $Threshold,

    [Parameter(Mandatory = $true)]
    [string] $MinimumThreshold,

    [Parameter(Mandatory = $true)]
    [string] $TestExitCodePath,

    [string] $ResultsDirectory
)

$ErrorActionPreference = 'Stop'
$culture = [Globalization.CultureInfo]::InvariantCulture
$numberStyle = [Globalization.NumberStyles]::AllowLeadingSign -bor [Globalization.NumberStyles]::AllowDecimalPoint

function Get-DecimalMatch {
    param([string] $Content, [string] $Pattern, [string] $Metric)

    $match = [regex]::Match($Content, $Pattern)
    if (-not $match.Success) {
        throw "Unable to extract $Metric coverage from '$SummaryPath'."
    }

    $value = [decimal]::Zero
    if (-not [decimal]::TryParse($match.Groups[1].Value, $numberStyle, $culture, [ref] $value) -or $value -lt 0 -or $value -gt 100) {
        throw "Coverage value for $Metric is invalid: '$($match.Groups[1].Value)'."
    }
    return $value
}

function Get-CoverageCount {
    param([string] $Content, [string] $Label, [string] $Metric)

    $match = [regex]::Match($Content, "(?im)^\s*$([regex]::Escape($Label)):\s*([0-9]+)\s*$")
    $value = 0L
    if (-not $match.Success -or -not [long]::TryParse($match.Groups[1].Value, [ref] $value)) {
        throw "Unable to extract $Metric coverage count '$Label' from '$SummaryPath'."
    }
    return $value
}

$effectiveThreshold = [decimal]::Zero
$minimum = [decimal]::Zero
if (-not [decimal]::TryParse($Threshold, $numberStyle, $culture, [ref] $effectiveThreshold) -or
    -not [decimal]::TryParse($MinimumThreshold, $numberStyle, $culture, [ref] $minimum) -or
    $minimum -lt 0 -or $minimum -gt 100 -or
    $effectiveThreshold -lt $minimum -or $effectiveThreshold -gt 100) {
    Write-Error "Quality Gate threshold '$Threshold' is invalid; it must be between $MinimumThreshold and 100."
    exit 1
}

if (-not (Test-Path -LiteralPath $TestExitCodePath -PathType Leaf)) {
    Write-Error "Test execution exit-code file was not produced: '$TestExitCodePath'."
    exit 1
}

$testExitText = (Get-Content -LiteralPath $TestExitCodePath -Raw).Trim()
if ($testExitText -match '^TEST_EXIT_CODE=') {
    $testExitText = $testExitText -replace '^TEST_EXIT_CODE=', ''
}
$testExitCode = 0
if ($testExitText -notmatch '^-?\d+$' -or
    -not [int]::TryParse($testExitText, [Globalization.NumberStyles]::Integer, $culture, [ref] $testExitCode) -or
    $testExitCode -ne 0) {
    Write-Error "Tests failed or returned an invalid exit code: '$testExitText'."
    exit 1
}

if (-not (Test-Path -LiteralPath $SummaryPath -PathType Leaf)) {
    Write-Error "ReportGenerator text summary was not produced: '$SummaryPath'."
    exit 1
}

$content = Get-Content -LiteralPath $SummaryPath -Raw
$reportedLineRate = Get-DecimalMatch $content '(?im)^\s*Line coverage:\s*([0-9]+(?:\.[0-9]+)?)%' 'line'
$reportedBranchRate = Get-DecimalMatch $content '(?im)^\s*Branch coverage:\s*([0-9]+(?:\.[0-9]+)?)%' 'branch'
$reportedMethodRate = Get-DecimalMatch $content '(?im)^\s*Method coverage:\s*([0-9]+(?:\.[0-9]+)?)%' 'method'

$lineCovered = Get-CoverageCount $content 'Covered lines' 'line'
$lineTotal = Get-CoverageCount $content 'Coverable lines' 'line'
$branchCovered = Get-CoverageCount $content 'Covered branches' 'branch'
$branchTotal = Get-CoverageCount $content 'Total branches' 'branch'
$methodCovered = Get-CoverageCount $content 'Covered methods' 'method'
$methodTotal = Get-CoverageCount $content 'Total methods' 'method'

foreach ($metric in @(
    @{ Name = 'line'; Covered = $lineCovered; Total = $lineTotal }
    @{ Name = 'branch'; Covered = $branchCovered; Total = $branchTotal }
    @{ Name = 'method'; Covered = $methodCovered; Total = $methodTotal }
)) {
    if ($metric.Total -le 0 -or $metric.Covered -lt 0 -or $metric.Covered -gt $metric.Total) {
        Write-Error "$($metric.Name) coverage counters are invalid in '$SummaryPath'."
        exit 1
    }
}

$metrics = @(
    [pscustomobject]@{
        Name = 'Line'
        Rate = [decimal]::Divide(([decimal] $lineCovered * 100), [decimal] $lineTotal)
        ReportedRate = $reportedLineRate
        Pass = (([decimal] $lineCovered * 100) -ge ($effectiveThreshold * [decimal] $lineTotal))
    }
    [pscustomobject]@{
        Name = 'Branch'
        Rate = [decimal]::Divide(([decimal] $branchCovered * 100), [decimal] $branchTotal)
        ReportedRate = $reportedBranchRate
        Pass = (([decimal] $branchCovered * 100) -ge ($effectiveThreshold * [decimal] $branchTotal))
    }
    [pscustomobject]@{
        Name = 'Method'
        Rate = [decimal]::Divide(([decimal] $methodCovered * 100), [decimal] $methodTotal)
        ReportedRate = $reportedMethodRate
        Pass = (([decimal] $methodCovered * 100) -ge ($effectiveThreshold * [decimal] $methodTotal))
    }
)
foreach ($metric in $metrics) {
    if (($metric.Rate - $metric.ReportedRate) -ge [decimal] 0.1 -or
        ($metric.ReportedRate - $metric.Rate) -ge [decimal] 0.1) {
        Write-Error "$($metric.Name) coverage percentage does not match its covered/total counters in '$SummaryPath'."
        exit 1
    }
}
$lineRate = $metrics[0].Rate
$branchRate = $metrics[1].Rate
$methodRate = $metrics[2].Rate

$failures = @($metrics | Where-Object { -not $_.Pass })
$summaryPath = $env:GITHUB_STEP_SUMMARY
if ($summaryPath) {
    $rows = $metrics | ForEach-Object {
        $displayRate = $_.Rate.ToString('0.##', $culture)
        $status = if ($_.Pass) { 'PASS' } else { 'FAIL' }
        "| $($_.Name) coverage | $displayRate% | $effectiveThreshold% | $status |"
    }
    @(
        '## Coverage quality gate'
        ''
        "Effective minimum: $effectiveThreshold% (configured default: $minimum%)."
        ''
        '| Metric | Result | Minimum | Status |'
        '| --- | ---: | ---: | --- |'
        $rows
        ''
    ) | Add-Content -LiteralPath $summaryPath
}

if ($ResultsDirectory) {
    New-Item -ItemType Directory -Force -Path $ResultsDirectory | Out-Null
    $lineRate.ToString($culture) | Set-Content -LiteralPath (Join-Path $ResultsDirectory 'line-rate.txt')
    $branchRate.ToString($culture) | Set-Content -LiteralPath (Join-Path $ResultsDirectory 'branch-rate.txt')
    $methodRate.ToString($culture) | Set-Content -LiteralPath (Join-Path $ResultsDirectory 'method-rate.txt')
}

if ($failures.Count -gt 0) {
    $failureText = ($failures | ForEach-Object { "$($_.Name) coverage $($_.Rate.ToString('0.############################', $culture))% is below the required $effectiveThreshold%." }) -join ' '
    Write-Error "Quality Gate failed: $failureText"
    exit 1
}

Write-Host "QUALITY GATE: PASSED (minimum $effectiveThreshold% for line, branch and method coverage)."
foreach ($metric in $metrics) {
    Write-Host "$($metric.Name) coverage: $($metric.Rate.ToString('0.##', $culture))% [PASSED]"
}
exit 0
