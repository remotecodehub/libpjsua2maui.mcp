namespace libpjsua2maui.mcp.Knowledge;

/// <summary>Classifies ownership only when source evidence supports the classification.</summary>
public enum LifecycleOwnership
{
    Owned,
    Borrowed,
    Transferred,
    Unknown,
    NotApplicable
}
