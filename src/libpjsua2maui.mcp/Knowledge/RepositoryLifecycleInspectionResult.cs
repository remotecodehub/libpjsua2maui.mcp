namespace libpjsua2maui.mcp.Knowledge;

internal sealed record RepositoryLifecycleInspectionResult(
    IReadOnlyList<LifecycleFact> Facts,
    SourceInspectionCoverage Coverage);
