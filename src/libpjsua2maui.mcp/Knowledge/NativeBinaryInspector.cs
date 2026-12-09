namespace libpjsua2maui.mcp.Knowledge;

/// <summary>Classifies native package artifacts from their package-relative RID and path.</summary>
public sealed class NativeBinaryInspector
{
    public async Task<NativeBinaryEvidence> InspectAsync(
        PackageAcquisitionResult acquisition,
        PackageArtifact artifact,
        KnowledgePlatform platform,
        Stream artifactStream,
        IReadOnlyCollection<string> symbols,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(acquisition);
        ArgumentNullException.ThrowIfNull(artifact);
        ArgumentNullException.ThrowIfNull(artifactStream);
        ArgumentNullException.ThrowIfNull(symbols);
        cancellationToken.ThrowIfCancellationRequested();

        var architecture = InferArchitecture(artifact.RuntimeIdentifier, artifact.RelativePath);
        var evidenceText = architecture is null
            ? $"Native artifact '{artifact.RelativePath}' has insufficient RID/path evidence for architecture classification."
            : $"Native artifact '{artifact.RelativePath}' is classified as architecture '{architecture}' from RID/path metadata.";
        var provenance = FactProvenance(acquisition, artifact, platform, evidenceText);
        var status = architecture is null ? KnowledgeFactStatus.Unknown : KnowledgeFactStatus.Established;
        var gap = architecture is null ? EvidenceGapReason.InsufficientArtifacts : (EvidenceGapReason?)null;

        return new NativeBinaryEvidence(
            acquisition.Manifest.Identity,
            artifact.RelativePath,
            platform,
            artifact.TargetFramework,
            artifact.RuntimeIdentifier,
            architecture,
            null,
            status,
            provenance,
            gap,
            []);
    }

    public static string? InferArchitecture(string? runtimeIdentifier, string artifactPath)
    {
        var rid = runtimeIdentifier?.ToLowerInvariant();
        if (!string.IsNullOrWhiteSpace(rid))
        {
            if (rid.EndsWith("-arm64", StringComparison.Ordinal)) return "arm64";
            if (rid.EndsWith("-x64", StringComparison.Ordinal)) return "x64";
            if (rid.EndsWith("-x86", StringComparison.Ordinal)) return "x86";
            if (rid.EndsWith("-arm", StringComparison.Ordinal)) return "arm";
        }

        var segments = artifactPath.Replace('\\', '/').Split('/', StringSplitOptions.RemoveEmptyEntries);
        var runtimesIndex = Array.FindIndex(segments, segment => segment.Equals("runtimes", StringComparison.OrdinalIgnoreCase));
        if (runtimesIndex >= 0 && runtimesIndex + 1 < segments.Length)
        {
            var ridSegment = segments[runtimesIndex + 1].ToLowerInvariant();
            if (ridSegment.EndsWith("-arm64", StringComparison.Ordinal)) return "arm64";
            if (ridSegment.EndsWith("-x64", StringComparison.Ordinal)) return "x64";
            if (ridSegment.EndsWith("-x86_64", StringComparison.Ordinal)) return "x86_64";
            if (ridSegment.EndsWith("-x86", StringComparison.Ordinal)) return "x86";
            if (ridSegment.EndsWith("-arm", StringComparison.Ordinal)) return "arm";
        }

        return null;
    }

    private static FactProvenance FactProvenance(PackageAcquisitionResult acquisition, PackageArtifact artifact, KnowledgePlatform platform, string evidence)
    {
        return new FactProvenance(acquisition.Manifest.Identity, ProvenanceKind.PackageArtifact, artifact.RelativePath, sourceReference: artifact.RelativePath, limitations: "Static binary symbol inspection does not prove runtime loading or successful invocation.", targetFramework: artifact.TargetFramework, runtimeIdentifier: artifact.RuntimeIdentifier, evidence: evidence);
    }
}
