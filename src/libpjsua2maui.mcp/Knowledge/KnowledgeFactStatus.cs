namespace libpjsua2maui.mcp.Knowledge;

/// <summary>States how strongly a relationship or lifecycle fact is established.</summary>
public enum KnowledgeFactStatus
{
    Established,
    Partial,
    Unknown,
    Conflicting,
    Unparsed,
    NotApplicable,
    NotValidated
}
