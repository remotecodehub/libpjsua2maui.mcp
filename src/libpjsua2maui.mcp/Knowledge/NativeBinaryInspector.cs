using System.Diagnostics;

namespace libpjsua2maui.mcp.Knowledge;

/// <summary>Inspects exact native package artifacts with platform tools when those tools are available.</summary>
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

        var tool = FindInspectionTool(artifact.RelativePath);
        if (tool is null)
        {
            var unavailable = FactProvenance(acquisition, artifact, platform, "No platform native-symbol inspection tool is available.");
            return new NativeBinaryEvidence(acquisition.Manifest.Identity, artifact.RelativePath, platform, artifact.TargetFramework, artifact.RuntimeIdentifier, null, null, KnowledgeFactStatus.Unknown, unavailable, EvidenceGapReason.BinaryInspectionToolUnavailable);
        }

        var fileName = Path.Combine(Path.GetTempPath(), $"libpjsua2maui-{Guid.NewGuid():N}{Path.GetExtension(artifact.RelativePath)}");
        try
        {
            await using (var file = new FileStream(fileName, FileMode.CreateNew, FileAccess.Write, FileShare.None, 81920, useAsync: true))
            {
                await artifactStream.CopyToAsync(file, cancellationToken);
            }

            var output = await RunToolAsync(tool.Value.Command, tool.Value.BuildArguments(fileName), cancellationToken);
            if (!output.Success)
            {
                var failed = FactProvenance(acquisition, artifact, platform, $"The native inspection tool '{tool.Value.Command}' could not inspect the artifact: {output.Error}");
                return new NativeBinaryEvidence(acquisition.Manifest.Identity, artifact.RelativePath, platform, artifact.TargetFramework, artifact.RuntimeIdentifier, null, null, KnowledgeFactStatus.Unknown, failed, EvidenceGapReason.BinaryInspectionToolUnavailable);
            }

            var exactSymbols = symbols.Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal).ToArray();
            foreach (var symbol in exactSymbols)
            {
                var matches = ParseSymbolMatches(output.StandardOutput, symbol);
                if (matches == 0)
                {
                    continue;
                }
            }

            var found = exactSymbols.Where(symbol => ParseSymbolMatches(output.StandardOutput, symbol) > 0).ToArray();
            var status = found.Length == exactSymbols.Length
                ? KnowledgeFactStatus.Established
                : found.Length == 0
                    ? KnowledgeFactStatus.Unknown
                    : KnowledgeFactStatus.Partial;
            var evidenceText = exactSymbols.Length == 0
                ? $"The artifact was inspected with '{tool.Value.Command}', but no exact wrapper entry-point symbols were supplied."
                : $"The artifact was inspected with '{tool.Value.Command}'; found {found.Length} of {exactSymbols.Length} exact symbols.";
            var gap = found.Length == exactSymbols.Length
                ? (EvidenceGapReason?)null
                : exactSymbols.Length == 0
                    ? EvidenceGapReason.InsufficientArtifacts
                    : found.Length == 0
                        ? EvidenceGapReason.MissingNativeBinaryEvidence
                        : EvidenceGapReason.AmbiguousNativeTarget;
            var provenance = FactProvenance(acquisition, artifact, platform, evidenceText);
            return new NativeBinaryEvidence(acquisition.Manifest.Identity, artifact.RelativePath, platform, artifact.TargetFramework, artifact.RuntimeIdentifier, null, exactSymbols.Length == 1 ? exactSymbols[0] : null, status, provenance, gap);
        }
        finally
        {
            if (File.Exists(fileName))
            {
                File.Delete(fileName);
            }
        }
    }

    private static (string Command, Func<string, string> BuildArguments)? FindInspectionTool(string artifactPath)
    {
        var extension = Path.GetExtension(artifactPath).ToLowerInvariant();
        if (extension is ".dll")
        {
            return FindFirst(["llvm-readobj", "dumpbin"], "llvm-readobj")
                ? ("llvm-readobj", path => $"--symbols \"{path}\"")
                : FindFirst(["dumpbin"], "dumpbin")
                    ? ("dumpbin", path => $"/symbols \"{path}\"")
                    : null;
        }
        return FindFirst(["llvm-nm", "nm"], "llvm-nm")
            ? ("llvm-nm", path => $"-g \"{path}\"")
            : FindFirst(["nm"], "nm")
                ? ("nm", path => $"-g \"{path}\"")
                : null;
    }

    private static bool FindFirst(IReadOnlyCollection<string> commands, string preferred)
    {
        return commands.Any(command => command.Equals(preferred, StringComparison.OrdinalIgnoreCase) && CanResolve(command));
    }

    private static bool CanResolve(string command)
    {
        try
        {
            using var process = Process.Start(new ProcessStartInfo
            {
                FileName = command,
                Arguments = "--version",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            });
            process?.WaitForExit(2000);
            return process is not null;
        }
        catch
        {
            return false;
        }
    }

    private static async Task<(bool Success, string StandardOutput, string Error)> RunToolAsync(string command, string arguments, CancellationToken cancellationToken)
    {
        try
        {
            using var process = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = command,
                    Arguments = arguments,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                }
            };
            process.Start();
            var output = await process.StandardOutput.ReadToEndAsync(cancellationToken);
            var error = await process.StandardError.ReadToEndAsync(cancellationToken);
            await process.WaitForExitAsync(cancellationToken);
            return (process.ExitCode == 0, output, error);
        }
        catch (Exception exception) when (exception is InvalidOperationException or IOException)
        {
            return (false, string.Empty, exception.Message);
        }
        catch (Exception exception) when (exception is System.ComponentModel.Win32Exception)
        {
            return (false, string.Empty, exception.Message);
        }
    }

    private static int ParseSymbolMatches(string output, string symbol)
    {
        return output.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
            .Count(line => line.Split([' ', '\t'], StringSplitOptions.RemoveEmptyEntries)
                .Any(part => part.Equals(symbol, StringComparison.Ordinal) || part.Contains($"_{symbol}", StringComparison.Ordinal)));
    }

    private static FactProvenance FactProvenance(PackageAcquisitionResult acquisition, PackageArtifact artifact, KnowledgePlatform platform, string evidence)
    {
        return new FactProvenance(acquisition.Manifest.Identity, ProvenanceKind.PackageArtifact, artifact.RelativePath, sourceReference: artifact.RelativePath, limitations: "Static binary symbol inspection does not prove runtime loading or successful invocation.", targetFramework: artifact.TargetFramework, runtimeIdentifier: artifact.RuntimeIdentifier, evidence: evidence);
    }
}
