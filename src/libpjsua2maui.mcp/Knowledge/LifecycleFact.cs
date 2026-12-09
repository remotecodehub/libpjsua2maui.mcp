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

    /// <summary>Creates a lifecycle fact tied to a managed parameter or returned value.</summary>
    public LifecycleFact(
        LifecycleValuePosition valuePosition,
        KnowledgeSetIdentity knowledgeSet,
        KnowledgeNodeReference subject,
        LifecycleFactKind kind,
        KnowledgeFactStatus status,
        string? valueName = null,
        int? valueIndex = null,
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
        : this(
            knowledgeSet,
            subject,
            kind,
            status,
            value,
            provenance,
            confidence,
            relatedSubject,
            ownership,
            operation,
            lastProvenEdge,
            missingEvidence,
            runtimeStatus,
            requiresRuntimeValidation)
    {
        if (!Enum.IsDefined(valuePosition))
        {
            throw new ArgumentOutOfRangeException(nameof(valuePosition));
        }

        if (valueIndex is < 0 || (valuePosition == LifecycleValuePosition.ReturnValue && valueIndex is not null))
        {
            throw new ArgumentOutOfRangeException(nameof(valueIndex));
        }

        ValuePosition = valuePosition;
        ValueName = OptionalText(valueName, nameof(valueName));
        ValueIndex = valueIndex;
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

    /// <summary>Identifies a parameter or return-value boundary when the fact is boundary-specific.</summary>
    public LifecycleValuePosition? ValuePosition { get; private init; }

    /// <summary>The parameter name or managed return type associated with the boundary fact.</summary>
    public string? ValueName { get; private init; }

    /// <summary>The zero-based parameter position when <see cref="ValuePosition"/> is <see cref="LifecycleValuePosition.Parameter"/>.</summary>
    public int? ValueIndex { get; private init; }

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
