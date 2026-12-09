namespace libpjsua2maui.mcp.Knowledge;

/// <summary>Records the interpretation of one exact native symbol observation.</summary>
public sealed record NativeSymbolEvidence
{
    public NativeSymbolEvidence(
        string symbol,
        bool found,
        bool? defined,
        bool? exported,
        bool? local,
        string? architecture = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(symbol);
        Symbol = symbol;
        Found = found;
        Defined = defined;
        Exported = exported;
        Local = local;
        Architecture = architecture;
    }

    public string Symbol { get; }
    public bool Found { get; }
    public bool? Defined { get; }
    public bool? Exported { get; }
    public bool? Local { get; }
    public string? Architecture { get; }
}
