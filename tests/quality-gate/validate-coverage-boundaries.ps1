$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent (Split-Path -Parent $PSScriptRoot)
$validator = Join-Path $root 'scripts/quality-gate/validate-coverage.ps1'
$shell = Get-Command pwsh -ErrorAction SilentlyContinue
if (-not $shell) {
    $shell = Get-Command powershell.exe -ErrorAction Stop
}
$scratch = Join-Path ([IO.Path]::GetTempPath()) "quality-gate-boundaries-$([guid]::NewGuid().ToString('N'))"
New-Item -ItemType Directory -Path $scratch | Out-Null

try {
    $cases = @(
        @{ Metric = 'Line'; Value = '84.99'; Expected = 1 }
        @{ Metric = 'Line'; Value = '85.00'; Expected = 0 }
        @{ Metric = 'Line'; Value = '85.01'; Expected = 0 }
        @{ Metric = 'Branch'; Value = '84.99'; Expected = 1 }
        @{ Metric = 'Branch'; Value = '85.00'; Expected = 0 }
        @{ Metric = 'Branch'; Value = '85.01'; Expected = 0 }
        @{ Metric = 'Method'; Value = '84.99'; Expected = 1 }
        @{ Metric = 'Method'; Value = '85.00'; Expected = 0 }
        @{ Metric = 'Method'; Value = '85.01'; Expected = 0 }
    )

    foreach ($case in $cases) {
        $coverage = @{
            Line = @{ Covered = 95; Total = 100 }
            Branch = @{ Covered = 95; Total = 100 }
            Method = @{ Covered = 95; Total = 100 }
        }
        $counts = switch ($case.Value) {
            '84.99' { @{ Covered = 8499; Total = 10000 } }
            '85.00' { @{ Covered = 85; Total = 100 } }
            '85.01' { @{ Covered = 8501; Total = 10000 } }
        }
        $coverage[$case.Metric] = $counts
        $rates = @{ Line = '95'; Branch = '95'; Method = '95' }
        $rates[$case.Metric] = $case.Value
        $summary = @"
Line coverage: $($rates.Line)%
Covered lines: $($coverage.Line.Covered)
Coverable lines: $($coverage.Line.Total)
Branch coverage: $($rates.Branch)%
Covered branches: $($coverage.Branch.Covered)
Total branches: $($coverage.Branch.Total)
Method coverage: $($rates.Method)%
Covered methods: $($coverage.Method.Covered)
Total methods: $($coverage.Method.Total)
"@
        $summaryPath = Join-Path $scratch "$($case.Metric)-$($case.Value).txt"
        $exitCodePath = Join-Path $scratch 'test-exit-code.txt'
        Set-Content -LiteralPath $summaryPath -Value $summary
        Set-Content -LiteralPath $exitCodePath -Value 'TEST_EXIT_CODE=0'
        $arguments = @(
            '-NoProfile', '-File', "`"$validator`"",
            '-SummaryPath', "`"$summaryPath`"",
            '-Threshold', '85',
            '-MinimumThreshold', '85',
            '-TestExitCodePath', "`"$exitCodePath`""
        )
        $process = Start-Process -FilePath $shell.Source -ArgumentList $arguments -Wait -PassThru -NoNewWindow
        if ($process.ExitCode -ne $case.Expected) {
            throw "$($case.Metric) $($case.Value)% returned exit code $($process.ExitCode); expected $($case.Expected)."
        }
        Write-Host "$($case.Metric) $($case.Value)% boundary case passed."
    }
} finally {
    if (Test-Path -LiteralPath $scratch) {
        Remove-Item -LiteralPath $scratch -Recurse -Force
    }
}
