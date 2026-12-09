using libpjsua2maui.mcp;

namespace libpjsua2maui.mcp.stdio;

/// <summary>
/// Provides host-level health information for the stdio executable.
/// </summary>
public sealed class StdioHealthCheckService : IMcpHostHealthCheckService
{
    /// <summary>
    /// Returns the formatted version string for the stdio host.
    /// </summary>
    /// <param name="version">The assembly version to format, or null for a default fallback.</param>
    /// <returns>A formatted version string, or "unknown" if the version is null.</returns>
    public static string FormatVersion(Version? version)
    {
        return version?.ToString() ?? "unknown";
    }

    /// <summary>
    /// Gets the current host status and its version.
    /// </summary>
    public McpHostHealthCheckResult GetStatus()
    {
        var version = FormatVersion(typeof(StdioHealthCheckService).Assembly.GetName().Version);

        return new McpHostHealthCheckResult(
            Status: "Healthy",
            Transport: "stdio",
            Version: version);
    }
}
