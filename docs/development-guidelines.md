# Development Guidelines

## General

Implement the smallest coherent change that satisfies the requirement. Read the existing solution before introducing abstractions. Prefer framework-supported .NET facilities over custom infrastructure.

## C# style

- Use modern .NET 10 language/runtime features supported by the solution.
- Prefer primary constructors for dependency injection and simple immutable dependencies.
- Use nullable reference types consistently.
- Prefer `async`/`await` for I/O and cancellation-aware APIs.
- Pass `CancellationToken` through asynchronous call chains.
- Prefer expression-bodied members only where the expression is clearer; do not use compressed single-line method bodies as a general style.
- Keep ordinary methods block-bodied and readable.
- One top-level named type per `.cs` file.
- A common generic implementation and its intentionally coupled generic companion/specialization may share a file when this is materially clearer.
- Prefer records/readonly models for metadata and query results where mutation is not required.
- Prefer collection expressions, pattern matching, switch expressions, and target-typed construction when they improve clarity.
- Avoid premature abstractions and speculative extension points.

## API and errors

Public APIs must have stable contracts and useful XML documentation. Validate user/tool input at boundaries. Errors returned through MCP must explain the failed lookup and, where possible, suggest the appropriate package/version/platform context. Never hide indexing or parsing failures as an empty successful result.

## Package knowledge

Use the exact package version as a first-class key. Preserve source provenance. If a symbol cannot be mapped confidently to a native pjproject symbol, say so rather than guessing. Prefer generated C# metadata for consumer-facing signatures and SWIG/interface/native source only as enrichment.

## MCP design

Tools should answer focused agent questions rather than expose arbitrary file-system access. Results should be structured, concise, and source-aware. Resources should expose stable reference material that an agent can retrieve without repeatedly performing expensive indexing.

## Tests

Core query and parsing behavior must be unit tested. Include version/platform cases. Host tests should verify MCP registration and transport behavior. Tests must not require unavailable native Android/iOS/macOS binaries merely to validate package metadata behavior.

### Mandatory coverage validation

The minimum is 85% for line, branch, and method coverage. This keeps all three dimensions mandatory while setting the floor below the historical 86.7% branch result; line and method coverage remain higher. The single authoritative default, `QualityGateDefaultThreshold`, is in the repository-root `Directory.Build.props`. `QualityGateThreshold` is the effective MSBuild property and may be raised temporarily; values below 85 are rejected.

```powershell
dotnet tool restore
dotnet test ./tests/libpjsua2maui.mcp.unittests/libpjsua2maui.mcp.unittests.csproj -c Release
dotnet test ./tests/libpjsua2maui.mcp.unittests/bin/Release/net11.0/libpjsua2maui.mcp.unittests.exe -- --report-trx --report-trx-filename test-results.trx --results-directory ./tests/libpjsua2maui.mcp.unittests/TestResults/ManualCoverage --coverlet --coverlet-output-format cobertura
dotnet tool run reportgenerator -reports:"./tests/libpjsua2maui.mcp.unittests/TestResults/ManualCoverage/coverage.cobertura.*.xml" -targetdir:"./tests/libpjsua2maui.mcp.unittests/TestResults/ManualCoverage/Report" -reporttypes:"MarkdownSummary;TextSummary" -classfilters:"+libpjsua2maui.mcp*;-Program"
dotnet build ./tests/libpjsua2maui.mcp.unittests/libpjsua2maui.mcp.unittests.csproj -c Release -t:QualityGate
dotnet build ./tests/libpjsua2maui.mcp.unittests/libpjsua2maui.mcp.unittests.csproj -c Release -t:QualityGateExecutable
dotnet build ./tests/libpjsua2maui.mcp.unittests/libpjsua2maui.mcp.unittests.csproj -c Release -t:QualityGate -p:QualityGateThreshold=90
```

The first command restores the repository-local ReportGenerator tool. The following commands run unit tests, generate and summarize Cobertura coverage, and execute each explicit gate target. The last command demonstrates a temporary stricter threshold; do not lower the 85% floor. The targets are explicit and a default build does not unexpectedly run the test suite.

GitHub Actions resolves `QualityGateThreshold` and `QualityGateDefaultThreshold` through MSBuild, then invokes the same validator used by both local targets. The gate compares exact covered/total counters without rounding. It fails on test or ReportGenerator errors, missing/invalid exit-code artifacts, missing reports or coverage counters, and any line, branch, or method result below the effective threshold. CI publishes the effective threshold and coverage table in the workflow summary.

## Dependencies

Keep dependencies minimal. The core must remain independent from ASP.NET. Transport-specific packages belong in the corresponding host. Avoid adding a dependency solely to save a few lines of straightforward code.

## Documentation

When behavior, public tools, architecture, package ingestion, or release behavior changes, update the corresponding document under `docs/`. Roadmap items should only be marked complete after their stated acceptance criteria are met and the mandatory quality gate passes.
