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
            UnsupportedUnparsedConstructs = UnsupportedUnparsedConstructs + other.UnsupportedUnparsedConstructs
        };
    }
}
