namespace libpjsua2maui.mcp.Knowledge;

/// <summary>Records symbol-level static linkage evidence from one exact native package artifact.</summary>
public sealed record NativeBinaryEvidence
{
    public NativeBinaryEvidence(
        KnowledgeSetIdentity knowledgeSet,
        string artifactPath,
        KnowledgePlatform platform,
        string? targetFramework,
        string? runtimeIdentifier,
        string? architecture,
        string? symbol,
        KnowledgeFactStatus status,
        FactProvenance provenance,
        EvidenceGapReason? gapReason = null,
        IReadOnlyList<NativeSymbolEvidence>? symbols = null)
    {
        KnowledgeSet = knowledgeSet ?? throw new ArgumentNullException(nameof(knowledgeSet));
        if (!PackagePathValidator.IsValid(artifactPath))
        {
            throw new ArgumentException("Artifact paths must be relative package paths using '/'.", nameof(artifactPath));
        }
        ArtifactPath = artifactPath;
        Platform = platform;
        TargetFramework = targetFramework;
        RuntimeIdentifier = runtimeIdentifier;
        Architecture = architecture;
        Symbol = symbol;
        Status = status;
        Provenance = provenance ?? throw new ArgumentNullException(nameof(provenance));
        GapReason = gapReason;
        Symbols = symbols is null ? [] : Array.AsReadOnly(symbols.ToArray());
    }

    public KnowledgeSetIdentity KnowledgeSet { get; }
    public string ArtifactPath { get; }
    public KnowledgePlatform Platform { get; }
    public string? TargetFramework { get; }
    public string? RuntimeIdentifier { get; }
    public string? Architecture { get; }
    public string? Symbol { get; }
    public KnowledgeFactStatus Status { get; }
    public FactProvenance Provenance { get; }
    public EvidenceGapReason? GapReason { get; }
    public IReadOnlyList<NativeSymbolEvidence> Symbols { get; }
}
