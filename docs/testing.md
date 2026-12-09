# Testing Strategy

The solution includes separate unit and integration test projects: `tests/libpjsua2maui.mcp.unittests` and `tests/libpjsua2maui.mcp.integrationtests`. The unit test project is included in the solution and references the Core, HTTP, and stdio projects.

## Test organization

Tests are organized into three top-level folders matching the production boundaries:

```text
tests/libpjsua2maui.mcp.unittests/
├─ MCP/
│  └─ TestSupport/{Fixtures,Mocks,Fakes,Helpers}/
├─ Http/
│  └─ TestSupport/{Fixtures,Mocks,Fakes,Helpers}/
└─ Stdio/
   └─ TestSupport/{Fixtures,Mocks,Fakes,Helpers}/
```

`MCP`, `Http`, and `Stdio` are the only top-level test areas. Test-support code belongs to the `TestSupport` folder of the area it serves and must not become an implicit shared test utility. If a helper is genuinely shared by two or more areas, move it to a deliberately documented common test-support location rather than copying it.

## Core

Test package discovery, version identity, assembly/XML parsing, symbol indexing, search ranking/filtering, platform metadata, provenance, native mapping, and error handling without loading native pjproject binaries.

Phase 2 tests also use deterministic synthetic enrichment records to verify typed managed/SWIG/native nodes, partial and unknown endpoints, lifecycle facts, conflict detection, version/set isolation, and JSON round-tripping. Repository evidence is represented in fixtures with repository provenance; it is not promoted to package provenance.

Historical Phase 2 hardening results recorded 172 passing tests and 97.4% line, 90.2% branch, and 98.1% method coverage under the former 90% policy. These historical figures are not a substitute for a current gate run.

Phase 2C tests must include exact P/Invoke/wrapper resolution, declaration/implementation gaps, overload families, package/source revision mismatch, architecture inference from RIDs and paths, absence of published architectures and platform isolation. A live integration test acquires `2.17.0.5` and `2.18.0` and persists a baseline comparison report. Synthetic descriptors must state whether they represent legacy or current revisions; synthetic name/type evidence must not validate a real baseline.

## MCP contract

Test that every tool has a stable schema, validates required inputs, returns deterministic structured output, and exposes useful error information. Include empty-result and ambiguous-result cases.

## stdio host

Run the actual executable as a child process and verify MCP initialization, tool/resource discovery, request/response flow, cancellation where applicable, and offline operation against a known local knowledge set. The stdio area includes a process-level CLI healthcheck test and an MCP client integration test that discovers and invokes the `healthcheck` tool.

## HTTP host

Run the actual ASP.NET host as a child process on a dynamically allocated loopback port. Verify `/api/health`, then use the MCP C# client over Streamable HTTP to initialize, discover the `healthcheck` tool, and invoke it at `/mcp`. Avoid coupling tests to a particular public deployment URL.

## Package fixtures

Keep small representative package/API fixtures in the `MCP/TestSupport/Fixtures` area when feasible. Include at least one generated SWIG-shaped type, a callback/delegate, an enum, a disposable/native-handle style type, and platform-specific metadata. Transport-specific fixtures belong under the corresponding `Http/TestSupport/Fixtures` or `Stdio/TestSupport/Fixtures` area. Fixtures must not redistribute third-party material beyond what the repository license permits.

## Test doubles

Use mocks, fakes, and stubs only when they isolate a meaningful boundary. Prefer small fakes for deterministic domain behavior and mocks for interaction verification. Keep test doubles local to the test area whose boundary they represent.

## Quality validation

The minimum acceptable coverage is 85% for lines, branches, and methods. All three are mandatory. The default is defined once as `QualityGateDefaultThreshold` in the repository-root `Directory.Build.props`; both local MSBuild targets and GitHub Actions use the same threshold and validator. The gate evaluates covered/total counters at full precision and rounds only displayed percentages.

Run commands from the repository root. Restore repository-local tools before using ReportGenerator:

```powershell
dotnet tool restore
dotnet test ./tests/libpjsua2maui.mcp.unittests/libpjsua2maui.mcp.unittests.csproj -c Release
dotnet test ./tests/libpjsua2maui.mcp.unittests/bin/Release/net11.0/libpjsua2maui.mcp.unittests.exe -- --report-trx --report-trx-filename test-results.trx --results-directory ./tests/libpjsua2maui.mcp.unittests/TestResults/ManualCoverage --coverlet --coverlet-output-format cobertura
dotnet tool run reportgenerator -reports:"./tests/libpjsua2maui.mcp.unittests/TestResults/ManualCoverage/coverage.cobertura.*.xml" -targetdir:"./tests/libpjsua2maui.mcp.unittests/TestResults/ManualCoverage/Report" -reporttypes:"MarkdownSummary;TextSummary" -classfilters:"+libpjsua2maui.mcp*;-Program"
Get-Content ./tests/libpjsua2maui.mcp.unittests/TestResults/ManualCoverage/Report/Summary.txt
dotnet build ./tests/libpjsua2maui.mcp.unittests/libpjsua2maui.mcp.unittests.csproj -c Release -t:QualityGate
dotnet build ./tests/libpjsua2maui.mcp.unittests/libpjsua2maui.mcp.unittests.csproj -c Release -t:QualityGateExecutable
```

The first test command runs the unit suite; the executable invocation generates TRX and Cobertura output; ReportGenerator produces the coverage summary. `QualityGate` and `QualityGateExecutable` are explicit local targets and do not run during a default build. To temporarily require a stricter threshold, append `-p:QualityGateThreshold=90` to either target invocation. Overrides below 85% are rejected.

CI reads the effective and default thresholds from MSBuild and runs the same validator after tests and ReportGenerator. The gate fails if tests fail, the test exit-code artifact is missing or invalid, ReportGenerator fails, reports/counters are missing or malformed, or any metric is below threshold. CI writes the effective threshold and actual coverage metrics to GitHub Actions Summary. A zero-test result or a successful build alone is not validation.
