# Skill: .NET Quality and Validation

## Purpose

Use for every C# implementation task, especially changes to Core package ingestion, indexing, persistence, or provenance.

## Rules

Follow `AGENTS.md` and `docs/development-guidelines.md`. Prefer primary constructors, nullable reference types, async APIs with cancellation, modern collection expressions/pattern matching, and clear block-bodied methods. Avoid compressed single-line methods except genuinely clear expression-bodied members. Keep one named type per file, with the documented generic companion exception.

## Local validation

The minimum is 85% for line, branch, and method coverage. `QualityGateDefaultThreshold` in the root `Directory.Build.props` is the authoritative default; `QualityGateThreshold` can be raised for a stricter run, but values below 85 are rejected. Both explicit MSBuild targets run locally and in CI:

```powershell
dotnet tool restore
dotnet test ./tests/libpjsua2maui.mcp.unittests/libpjsua2maui.mcp.unittests.csproj -c Release
dotnet test ./tests/libpjsua2maui.mcp.unittests/bin/Release/net11.0/libpjsua2maui.mcp.unittests.exe -- --report-trx --report-trx-filename test-results.trx --results-directory ./tests/libpjsua2maui.mcp.unittests/TestResults/ManualCoverage --coverlet --coverlet-output-format cobertura
dotnet tool run reportgenerator -reports:"./tests/libpjsua2maui.mcp.unittests/TestResults/ManualCoverage/coverage.cobertura.*.xml" -targetdir:"./tests/libpjsua2maui.mcp.unittests/TestResults/ManualCoverage/Report" -reporttypes:"MarkdownSummary;TextSummary" -classfilters:"+libpjsua2maui.mcp*;-Program"
dotnet build ./tests/libpjsua2maui.mcp.unittests/libpjsua2maui.mcp.unittests.csproj -c Release -t:QualityGate
dotnet build ./tests/libpjsua2maui.mcp.unittests/libpjsua2maui.mcp.unittests.csproj -c Release -t:QualityGateExecutable
dotnet build ./tests/libpjsua2maui.mcp.unittests/libpjsua2maui.mcp.unittests.csproj -c Release -t:QualityGate -p:QualityGateThreshold=90
```

The first test command runs the unit suite, the executable command generates TRX and Cobertura, and ReportGenerator creates the text/Markdown reports. The targets are explicit, so a default build does not unexpectedly run the test suite. Validate test and ReportGenerator exit codes plus all three coverage counters. The gate compares exact covered/total counts without rounding and fails on missing or malformed evidence. CI resolves the same MSBuild properties and invokes the same validator. A successful build or a zero-test result is not a passing validation.

The executable test step must run outside the filesystem/process sandbox when Microsoft Testing Platform or the test runner uses named pipes, IPC, child processes, or other host capabilities restricted by the sandbox. A sandbox `UnauthorizedAccessException` during runner handshake is environment evidence, not a product-test result; rerun the same command with the approved unsandboxed execution context before diagnosing implementation failures.

If the executable is blocked by environment/tooling limitations, report the exact command, full relevant error, failure stage, whether tests ran, and whether coverage XML was produced. Never lower thresholds, exclude relevant production code, or claim a gate pass without evidence.

## CI enforcement

GitHub Actions reads the effective and default thresholds from MSBuild and runs the shared validator after test and ReportGenerator steps. It reports the effective minimum and coverage metrics in the workflow summary; test, report-generation, artifact, parsing, and threshold failures keep CI failed.

## Validation workflow

1. Restore repository-local tools with `dotnet tool restore`.
2. Build the solution and execute the local test and quality-gate targets.
3. Ensure CI resolves the same threshold and validation logic.
4. If coverage is below threshold, add meaningful tests; do not lower the threshold or exclude relevant production code.
5. Check compiler/analyzer warnings introduced by the change.
6. Update tests, documentation, and roadmap state only when acceptance criteria and the relevant validation have passed.
