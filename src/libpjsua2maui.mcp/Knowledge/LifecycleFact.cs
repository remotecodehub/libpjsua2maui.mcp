namespace libpjsua2maui.mcp.Knowledge;

/// <summary>Represents an evidence-backed ownership, callback, handle, disposal, or lifecycle observation.</summary>
public sealed record LifecycleFact
{
    public LifecycleFact(
        KnowledgeSetIdentity knowledgeSet,
        KnowledgeNodeReference subject,
        LifecycleFactKind kind,
        KnowledgeFactStatus status,
        string? value = null,
        FactProvenance? provenance = null,
        KnowledgeConfidence confidence = KnowledgeConfidence.Unknown,
        KnowledgeNodeReference? relatedSubject = null,
        LifecycleOwnership? ownership = null,
        string? operation = null,
        string? lastProvenEdge = null,
        string? missingEvidence = null,
        KnowledgeFactStatus runtimeStatus = KnowledgeFactStatus.NotValidated,
        bool requiresRuntimeValidation = true)
    {
        KnowledgeSet = knowledgeSet ?? throw new ArgumentNullException(nameof(knowledgeSet));
        Subject = subject ?? throw new ArgumentNullException(nameof(subject));
        Kind = kind;
        Status = status;
        Confidence = confidence;
        Value = string.IsNullOrWhiteSpace(value) ? null : value;
        Provenance = provenance;
        RelatedSubject = relatedSubject;
        Ownership = ownership;
        Operation = OptionalText(operation, nameof(operation));
        LastProvenEdge = OptionalText(lastProvenEdge, nameof(lastProvenEdge));
        MissingEvidence = OptionalText(missingEvidence, nameof(missingEvidence));
        RuntimeStatus = runtimeStatus;
        RequiresRuntimeValidation = requiresRuntimeValidation;

        if (provenance is not null && provenance.KnowledgeSet != knowledgeSet)
        {
            throw new ArgumentException("Lifecycle provenance must belong to the same knowledge set.", nameof(provenance));
        }
    }

    public KnowledgeSetIdentity KnowledgeSet { get; }

    public KnowledgeNodeReference Subject { get; }

    public LifecycleFactKind Kind { get; }

    public KnowledgeFactStatus Status { get; }

    public KnowledgeConfidence Confidence { get; }

    public string? Value { get; }

    public FactProvenance? Provenance { get; }

    public KnowledgeNodeReference? RelatedSubject { get; }

    public LifecycleOwnership? Ownership { get; }

    public string? Operation { get; }

    public string? LastProvenEdge { get; }

    public string? MissingEvidence { get; }

    public KnowledgeFactStatus RuntimeStatus { get; }

    public bool RequiresRuntimeValidation { get; }

    private static string? OptionalText(string? value, string parameterName)
    {
        if (value is null)
        {
            return null;
        }

        if (string.IsNullOrWhiteSpace(value))
        {
            throw new ArgumentException("An optional lifecycle value must contain text when supplied.", parameterName);
        }

        return value;
    }
}
