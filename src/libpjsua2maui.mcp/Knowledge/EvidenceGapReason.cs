namespace libpjsua2maui.mcp.Knowledge;

/// <summary>Identifies the deterministic evidence gap that prevents a native mapping from being established.</summary>
public enum EvidenceGapReason
{
    MissingGeneratedSource,
    MissingManagedCall,
    MissingPInvokeDeclaration,
    MissingWrapperDefinition,
    MissingWrapperInvocation,
    MissingPjprojectDeclaration,
    MissingPjprojectImplementation,
    MissingNativeBinaryEvidence,
    UnsupportedSourceConstruct,
    AmbiguousOverload,
    AmbiguousNativeTarget,
    SourceRevisionMismatch,
    PackageIdentityMismatch,
    RuntimeOnlyBehavior,
    InsufficientArtifacts,
    BinaryInspectionToolUnavailable
}
