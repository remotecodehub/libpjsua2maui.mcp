namespace libpjsua2maui.mcp.Knowledge;

/// <summary>Deterministic denominators and resolutions observed while inspecting generated bindings.</summary>
public sealed record SourceInspectionCoverage
{
    public int ManagedTypesDiscovered { get; init; }
    public int ManagedMembersDiscovered { get; init; }
    public int ManagedMembersApplicableToSwig { get; init; }
    public int ManagedMembersWithSwigCalls { get; init; }
    public int ManagedMembersWithoutDirectSwigCall { get; init; }
    public int ManagedMembersNotApplicable { get; init; }
    public int ManagedMembersApplicabilityUnknown { get; init; }
    public int ManagedMembersUnparsed { get; init; }
    public int SwigCallsDiscovered { get; init; }
    public int SwigCallsWithoutPInvoke { get; init; }
    public int SwigCallsResolvedToPInvoke { get; init; }
    public int PInvokeDeclarationsDiscovered { get; init; }
    public int PInvokeDeclarationsResolvedToWrapper { get; init; }
    public int PInvokeDeclarationsUnresolved { get; init; }
    public int WrapperDefinitionsDiscovered { get; init; }
    public int WrapperInvocationsDiscovered { get; init; }
    public int WrapperInvocationsResolvedToPjprojectDeclaration { get; init; }
    public int WrapperInvocationsUnresolved { get; init; }
    public int PjprojectDeclarationsDiscovered { get; init; }
    public int PjprojectDeclarationsResolved { get; init; }
    public int PjprojectImplementationsDiscovered { get; init; }
    public int PjprojectDeclarationsResolvedToImplementation { get; init; }
    public int NativeBinaryArtifactsInspected { get; init; }
    public int NativeBinaryArtifactsNotInspected { get; init; }
    public int NativeSymbolsFound { get; init; }
    public int NativeSymbolsMissing { get; init; }
    public int NativeSymbolsAmbiguous { get; init; }
    public int NativeLinkageRelationshipsEstablished { get; init; }
    public int NativeLinkageRelationshipsPartial { get; init; }
    public int NativeLinkageRelationshipsUnknown { get; init; }
    public int UnsupportedUnparsedConstructs { get; init; }
    public int LifecycleTypesDiscovered { get; init; }
    public int LifecycleTypesInspected { get; init; }
    public int LifecycleCandidatesDiscovered { get; init; }
    public int LifecycleCandidatesInspected { get; init; }
    public int LifecycleCreationCandidates { get; init; }
    public int LifecycleOwnershipCandidates { get; init; }
    public int LifecycleHandleCandidates { get; init; }
    public int LifecycleDisposalCandidates { get; init; }
    public int LifecycleFinalizationCandidates { get; init; }
    public int LifecycleNativeDestructionCandidates { get; init; }
    public int LifecycleCallbackRegistrationCandidates { get; init; }
    public int LifecycleCallbackUnregistrationCandidates { get; init; }
    public int LifecycleDelegateRetentionCandidates { get; init; }
    public int LifecycleDirectorCandidates { get; init; }
    public int LifecycleDependencyCandidates { get; init; }
    public int LifecycleThreadingCandidates { get; init; }
    public int LifecycleEstablished { get; init; }
    public int LifecyclePartial { get; init; }
    public int LifecycleUnknown { get; init; }
    public int LifecycleUnparsed { get; init; }
    public int LifecycleNotApplicable { get; init; }
    public int LifecycleRuntimeNotValidated { get; init; }
    public int LifecycleSourceFilesConsidered { get; init; }
    public int LifecycleManagedSourceFilesConsidered { get; init; }
    public int LifecycleNativeSourceFilesConsidered { get; init; }
    public int LifecycleNativeHeaderFilesConsidered { get; init; }
    public int LifecycleAuditCandidatesDiscovered { get; init; }
    public int LifecycleAuditCandidatesMatched { get; init; }
    public int LifecycleAuditCandidatesUnparsed { get; init; }
    public int LifecyclePjprojectHeadersConsidered { get; init; }
    public int LifecyclePjprojectImplementationsConsidered { get; init; }
    public int LifecycleRepositorySourceFilesConsidered { get; init; }
    public int LifecycleRepositorySourceFilesMissing { get; init; }

    public SourceInspectionCoverage Add(SourceInspectionCoverage other)
    {
        ArgumentNullException.ThrowIfNull(other);
        return this with
        {
            ManagedTypesDiscovered = ManagedTypesDiscovered + other.ManagedTypesDiscovered,
            ManagedMembersDiscovered = ManagedMembersDiscovered + other.ManagedMembersDiscovered,
            ManagedMembersApplicableToSwig = ManagedMembersApplicableToSwig + other.ManagedMembersApplicableToSwig,
            ManagedMembersWithSwigCalls = ManagedMembersWithSwigCalls + other.ManagedMembersWithSwigCalls,
            ManagedMembersWithoutDirectSwigCall = ManagedMembersWithoutDirectSwigCall + other.ManagedMembersWithoutDirectSwigCall,
            ManagedMembersNotApplicable = ManagedMembersNotApplicable + other.ManagedMembersNotApplicable,
            ManagedMembersApplicabilityUnknown = ManagedMembersApplicabilityUnknown + other.ManagedMembersApplicabilityUnknown,
            ManagedMembersUnparsed = ManagedMembersUnparsed + other.ManagedMembersUnparsed,
            SwigCallsDiscovered = SwigCallsDiscovered + other.SwigCallsDiscovered,
            SwigCallsWithoutPInvoke = SwigCallsWithoutPInvoke + other.SwigCallsWithoutPInvoke,
            SwigCallsResolvedToPInvoke = SwigCallsResolvedToPInvoke + other.SwigCallsResolvedToPInvoke,
            PInvokeDeclarationsDiscovered = PInvokeDeclarationsDiscovered + other.PInvokeDeclarationsDiscovered,
            PInvokeDeclarationsResolvedToWrapper = PInvokeDeclarationsResolvedToWrapper + other.PInvokeDeclarationsResolvedToWrapper,
            PInvokeDeclarationsUnresolved = PInvokeDeclarationsUnresolved + other.PInvokeDeclarationsUnresolved,
            WrapperDefinitionsDiscovered = WrapperDefinitionsDiscovered + other.WrapperDefinitionsDiscovered,
            WrapperInvocationsDiscovered = WrapperInvocationsDiscovered + other.WrapperInvocationsDiscovered,
            WrapperInvocationsResolvedToPjprojectDeclaration = WrapperInvocationsResolvedToPjprojectDeclaration + other.WrapperInvocationsResolvedToPjprojectDeclaration,
            WrapperInvocationsUnresolved = WrapperInvocationsUnresolved + other.WrapperInvocationsUnresolved,
            PjprojectDeclarationsDiscovered = PjprojectDeclarationsDiscovered + other.PjprojectDeclarationsDiscovered,
            PjprojectDeclarationsResolved = PjprojectDeclarationsResolved + other.PjprojectDeclarationsResolved,
            PjprojectImplementationsDiscovered = PjprojectImplementationsDiscovered + other.PjprojectImplementationsDiscovered,
            PjprojectDeclarationsResolvedToImplementation = PjprojectDeclarationsResolvedToImplementation + other.PjprojectDeclarationsResolvedToImplementation,
            NativeBinaryArtifactsInspected = NativeBinaryArtifactsInspected + other.NativeBinaryArtifactsInspected,
            NativeBinaryArtifactsNotInspected = NativeBinaryArtifactsNotInspected + other.NativeBinaryArtifactsNotInspected,
            NativeSymbolsFound = NativeSymbolsFound + other.NativeSymbolsFound,
            NativeSymbolsMissing = NativeSymbolsMissing + other.NativeSymbolsMissing,
            NativeSymbolsAmbiguous = NativeSymbolsAmbiguous + other.NativeSymbolsAmbiguous,
            NativeLinkageRelationshipsEstablished = NativeLinkageRelationshipsEstablished + other.NativeLinkageRelationshipsEstablished,
            NativeLinkageRelationshipsPartial = NativeLinkageRelationshipsPartial + other.NativeLinkageRelationshipsPartial,
            NativeLinkageRelationshipsUnknown = NativeLinkageRelationshipsUnknown + other.NativeLinkageRelationshipsUnknown,
            UnsupportedUnparsedConstructs = UnsupportedUnparsedConstructs + other.UnsupportedUnparsedConstructs,
            LifecycleTypesDiscovered = LifecycleTypesDiscovered + other.LifecycleTypesDiscovered,
            LifecycleTypesInspected = LifecycleTypesInspected + other.LifecycleTypesInspected,
            LifecycleCandidatesDiscovered = LifecycleCandidatesDiscovered + other.LifecycleCandidatesDiscovered,
            LifecycleCandidatesInspected = LifecycleCandidatesInspected + other.LifecycleCandidatesInspected,
            LifecycleCreationCandidates = LifecycleCreationCandidates + other.LifecycleCreationCandidates,
            LifecycleOwnershipCandidates = LifecycleOwnershipCandidates + other.LifecycleOwnershipCandidates,
            LifecycleHandleCandidates = LifecycleHandleCandidates + other.LifecycleHandleCandidates,
            LifecycleDisposalCandidates = LifecycleDisposalCandidates + other.LifecycleDisposalCandidates,
            LifecycleFinalizationCandidates = LifecycleFinalizationCandidates + other.LifecycleFinalizationCandidates,
            LifecycleNativeDestructionCandidates = LifecycleNativeDestructionCandidates + other.LifecycleNativeDestructionCandidates,
            LifecycleCallbackRegistrationCandidates = LifecycleCallbackRegistrationCandidates + other.LifecycleCallbackRegistrationCandidates,
            LifecycleCallbackUnregistrationCandidates = LifecycleCallbackUnregistrationCandidates + other.LifecycleCallbackUnregistrationCandidates,
            LifecycleDelegateRetentionCandidates = LifecycleDelegateRetentionCandidates + other.LifecycleDelegateRetentionCandidates,
            LifecycleDirectorCandidates = LifecycleDirectorCandidates + other.LifecycleDirectorCandidates,
            LifecycleDependencyCandidates = LifecycleDependencyCandidates + other.LifecycleDependencyCandidates,
            LifecycleThreadingCandidates = LifecycleThreadingCandidates + other.LifecycleThreadingCandidates,
            LifecycleEstablished = LifecycleEstablished + other.LifecycleEstablished,
            LifecyclePartial = LifecyclePartial + other.LifecyclePartial,
            LifecycleUnknown = LifecycleUnknown + other.LifecycleUnknown,
            LifecycleUnparsed = LifecycleUnparsed + other.LifecycleUnparsed,
            LifecycleNotApplicable = LifecycleNotApplicable + other.LifecycleNotApplicable,
            LifecycleRuntimeNotValidated = LifecycleRuntimeNotValidated + other.LifecycleRuntimeNotValidated,
            LifecycleSourceFilesConsidered = LifecycleSourceFilesConsidered + other.LifecycleSourceFilesConsidered,
            LifecycleManagedSourceFilesConsidered = LifecycleManagedSourceFilesConsidered + other.LifecycleManagedSourceFilesConsidered,
            LifecycleNativeSourceFilesConsidered = LifecycleNativeSourceFilesConsidered + other.LifecycleNativeSourceFilesConsidered,
            LifecycleNativeHeaderFilesConsidered = LifecycleNativeHeaderFilesConsidered + other.LifecycleNativeHeaderFilesConsidered,
            LifecycleAuditCandidatesDiscovered = LifecycleAuditCandidatesDiscovered + other.LifecycleAuditCandidatesDiscovered,
            LifecycleAuditCandidatesMatched = LifecycleAuditCandidatesMatched + other.LifecycleAuditCandidatesMatched,
            LifecycleAuditCandidatesUnparsed = LifecycleAuditCandidatesUnparsed + other.LifecycleAuditCandidatesUnparsed,
            LifecyclePjprojectHeadersConsidered = LifecyclePjprojectHeadersConsidered + other.LifecyclePjprojectHeadersConsidered,
            LifecyclePjprojectImplementationsConsidered = LifecyclePjprojectImplementationsConsidered + other.LifecyclePjprojectImplementationsConsidered,
            LifecycleRepositorySourceFilesConsidered = LifecycleRepositorySourceFilesConsidered + other.LifecycleRepositorySourceFilesConsidered,
            LifecycleRepositorySourceFilesMissing = LifecycleRepositorySourceFilesMissing + other.LifecycleRepositorySourceFilesMissing
        };
    }
}
