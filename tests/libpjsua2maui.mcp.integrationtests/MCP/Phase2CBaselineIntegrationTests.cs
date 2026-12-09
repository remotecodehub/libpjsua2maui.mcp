using System.Diagnostics;
using System.Formats.Tar;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using libpjsua2maui.mcp.Knowledge;

namespace libpjsua2maui.mcp.integrationtests.MCP;

public sealed class Phase2CBaselineIntegrationTests
{
    [Fact]
    public async Task BothSupportedBaselinesAreAcquiredAndInspectedByProductionFlow()
    {
        var repositoryRoot = FindRepositoryRoot();
        var producerRoot = Path.Combine(repositoryRoot, "lib");
        var currentPjprojectRoot = Path.Combine(producerRoot, "lib", "pjproject");
        var temporaryStorage = Path.Combine(Path.GetTempPath(), $"libpjsua2maui-phase2c-{Guid.NewGuid():N}");
        var legacyPjprojectRoot = await ArchiveLegacyPjprojectAsync(currentPjprojectRoot, Path.GetTempPath());

        try
        {
            var legacyProducerRoot = await ArchiveRepositoryAsync(
                producerRoot,
                "7dfdd229f944b5f236b27cc19cdc97c3cf717567",
                "src/libpjsua2maui/Platforms/Windows/pjsua2maui/pjsua2/Account.cs",
                temporaryStorage);
            Assert.True(File.Exists(Path.Combine(legacyProducerRoot, "src", "libpjsua2maui", "Platforms", "Windows", "pjsua2maui", "pjsua2", "Account.cs")));
            using var httpClient = new HttpClient();
            var acquirer = new PackageAcquirer(
                httpClient,
                new PackageAcquisitionOptions(temporaryStorage));

            await DownloadPackageAsync(httpClient, temporaryStorage, "2.17.0.5");
            await DownloadPackageAsync(httpClient, temporaryStorage, "2.18.0");
            var legacy = await acquirer.AcquireAsync("2.17.0.5", TestContext.Current.CancellationToken);
            var current = await acquirer.AcquireAsync("2.18.0", TestContext.Current.CancellationToken);

            var legacyDescriptor = new SourceRepositoryDescriptor(
                legacyProducerRoot,
                "https://github.com/remotecodehub/libpjsua2maui.git",
                "7dfdd229f944b5f236b27cc19cdc97c3cf717567",
                "v2.17.0.5",
                legacyPjprojectRoot,
                "https://github.com/pjsip/pjproject.git",
                "5a457451fa2712ba18e12b01738e8ff3af2b26fd");
            var currentDescriptor = new SourceRepositoryDescriptor(
                producerRoot,
                "https://github.com/remotecodehub/libpjsua2maui.git",
                "97c4f575c2eedb6c4a362a9e9ab9226a1cb22769",
                "v2.18.0.0",
                currentPjprojectRoot,
                "https://github.com/pjsip/pjproject.git",
                "bd4a7189d83d94237b6f42f3b8274664dbe6ff94");

            var legacyExtractor = new PackageKnowledgeExtractor(legacyDescriptor);
            var currentExtractor = new PackageKnowledgeExtractor(currentDescriptor);
            var legacyResult = await legacyExtractor.ExtractAsync(legacy, TestContext.Current.CancellationToken);
            var currentResult = await currentExtractor.ExtractAsync(current, TestContext.Current.CancellationToken);

            var legacyReport = await CreateBaselineReportAsync("2.17.0.5", legacy, legacyResult);
            var currentReport = await CreateBaselineReportAsync("2.18.0", current, currentResult);

            Assert.Equal("2.17.0.5", legacyReport.Version);
            Assert.Equal("2.18.0", currentReport.Version);
            AssertLifecycleBaseline(legacyResult, legacy, legacyReport, "7dfdd229f944b5f236b27cc19cdc97c3cf717567", "5a457451fa2712ba18e12b01738e8ff3af2b26fd");
            AssertLifecycleBaseline(currentResult, current, currentReport, "97c4f575c2eedb6c4a362a9e9ab9226a1cb22769", "bd4a7189d83d94237b6f42f3b8274664dbe6ff94");
            AssertLifecycleAudit(legacyResult, legacyReport);
            AssertLifecycleAudit(currentResult, currentReport);
            Assert.NotEmpty(legacyReport.NativeRids);
            Assert.NotEmpty(currentReport.NativeRids);
            Assert.Contains("iossimulator-x64", legacyReport.NativeRids);
            Assert.Contains("maccatalyst-x64", legacyReport.NativeRids);
            Assert.DoesNotContain("iossimulator-x64", currentReport.NativeRids);
            Assert.DoesNotContain("maccatalyst-x64", currentReport.NativeRids);
            Assert.Equal(4, legacyReport.Tfms.Count);
            Assert.Equal(4, currentReport.Tfms.Count);
            Assert.All(legacyReport.NativeEvidence, item => Assert.NotNull(item.Architecture));
            Assert.All(currentReport.NativeEvidence, item => Assert.NotNull(item.Architecture));

            var reportDirectory = Path.Combine(repositoryRoot, "tests", "libpjsua2maui.mcp.integrationtests", "TestResults");
            Directory.CreateDirectory(reportDirectory);
            var reportPath = Path.Combine(reportDirectory, "phase2c-baselines.json");
            await File.WriteAllTextAsync(
                reportPath,
                JsonSerializer.Serialize(new
                {
                    acquiredAt = DateTimeOffset.UtcNow,
                    legacy = legacyReport,
                    current = currentReport
                }, new JsonSerializerOptions { WriteIndented = true }),
                TestContext.Current.CancellationToken);
        }
        finally
        {
            DeleteIfPresent(temporaryStorage);
            DeleteIfPresent(legacyPjprojectRoot);
        }
    }

    private static async Task<BaselineReport> CreateBaselineReportAsync(
        string expectedVersion,
        PackageAcquisitionResult acquisition,
        PackageExtractionResult result)
    {
        await using var packageStream = File.OpenRead(acquisition.ArtifactPath);
        using var sha = SHA256.Create();
        var hash = Convert.ToHexString(await sha.ComputeHashAsync(packageStream, TestContext.Current.CancellationToken));

        await using var reopened = File.OpenRead(acquisition.ArtifactPath);
        using var archive = new ZipArchive(reopened, ZipArchiveMode.Read);
        var nativeArtifacts = result.NativeBinaryEvidence
            .OrderBy(item => item.ArtifactPath, StringComparer.Ordinal)
            .ToArray();
        var nativeRids = nativeArtifacts
            .Select(item => item.RuntimeIdentifier)
            .Where(rid => !string.IsNullOrWhiteSpace(rid))
            .Select(rid => rid!)
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToArray();
        var architectures = nativeArtifacts
            .Select(item => item.Architecture)
            .Where(architecture => !string.IsNullOrWhiteSpace(architecture))
            .Select(architecture => architecture!)
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToArray();
        var tfms = acquisition.Manifest.Artifacts
            .Where(item => item.TargetFramework is not null)
            .Select(item => item.TargetFramework!)
            .Distinct(StringComparer.Ordinal)
            .Order(StringComparer.Ordinal)
            .ToArray();
        var sourceCount = archive.Entries.Count(entry =>
            entry.FullName.StartsWith("src/", StringComparison.OrdinalIgnoreCase));
        var assemblyCount = archive.Entries.Count(entry =>
            entry.FullName.StartsWith("lib/", StringComparison.OrdinalIgnoreCase)
            && entry.FullName.EndsWith("libpjsua2maui.dll", StringComparison.OrdinalIgnoreCase));

        return new BaselineReport(
            expectedVersion,
            hash,
            archive.Entries.Count,
            tfms,
            nativeRids,
            architectures,
            assemblyCount,
            sourceCount,
            acquisition.Manifest.Artifacts.Count(item => item.Kind == ArtifactKind.NativeLibrary),
            result.SourceCoverage.PInvokeDeclarationsDiscovered,
            result.SourceCoverage.ManagedTypesDiscovered,
            result.SourceCoverage.ManagedMembersDiscovered,
            result.SourceCoverage.LifecycleTypesDiscovered,
            result.SourceCoverage.LifecycleTypesInspected,
            result.SourceCoverage.LifecycleCandidatesDiscovered,
            result.SourceCoverage.LifecycleCandidatesInspected,
            result.SourceCoverage.LifecycleEstablished,
            result.SourceCoverage.LifecyclePartial,
            result.SourceCoverage.LifecycleUnknown,
            result.SourceCoverage.LifecycleUnparsed,
            result.SourceCoverage.LifecycleNotApplicable,
            result.SourceCoverage.LifecycleRuntimeNotValidated,
            result.SourceCoverage.LifecycleSourceFilesConsidered,
            result.SourceCoverage.LifecycleManagedSourceFilesConsidered,
            result.SourceCoverage.LifecycleNativeSourceFilesConsidered,
            result.SourceCoverage.LifecycleNativeHeaderFilesConsidered,
            result.SourceCoverage.LifecycleAuditCandidatesDiscovered,
            result.SourceCoverage.LifecycleAuditCandidatesMatched,
            result.SourceCoverage.LifecycleAuditCandidatesUnparsed,
            result.SourceCoverage.LifecyclePjprojectHeadersConsidered,
            result.SourceCoverage.LifecyclePjprojectImplementationsConsidered,
            result.SourceCoverage.LifecycleRepositorySourceFilesConsidered,
            result.SourceCoverage.LifecycleRepositorySourceFilesMissing,
            result.LifecycleFacts.Count,
            result.Relationships.Count(item => item.Status == KnowledgeFactStatus.Established),
            result.Relationships.Count(item => item.Status == KnowledgeFactStatus.Partial),
            result.Relationships.Count(item => item.Status == KnowledgeFactStatus.Unknown),
            result.Relationships.Count(item => item.Status == KnowledgeFactStatus.Conflicting),
            nativeArtifacts.Select(item => new NativeEvidenceReport(
                item.ArtifactPath,
                item.Platform.ToString(),
                item.TargetFramework,
                item.RuntimeIdentifier,
                item.Architecture,
                item.Status.ToString(),
                item.GapReason?.ToString())).ToArray());
    }

    private static void AssertLifecycleBaseline(
        PackageExtractionResult extraction,
        PackageAcquisitionResult acquisition,
        BaselineReport report,
        string producerRevision,
        string pjprojectRevision)
    {
        Assert.NotEmpty(extraction.LifecycleFacts);
        Assert.Equal(report.LifecycleCandidatesDiscovered, report.LifecycleCandidatesInspected);
        Assert.Equal(report.LifecycleFactCount, report.LifecycleCandidatesInspected);
        Assert.Equal(
            report.LifecycleEstablished + report.LifecyclePartial + report.LifecycleUnknown + report.LifecycleUnparsed + report.LifecycleNotApplicable,
            report.LifecycleCandidatesInspected);
        Assert.All(extraction.LifecycleFacts, fact =>
        {
            Assert.Equal(acquisition.Manifest.Identity, fact.KnowledgeSet);
            Assert.Equal(KnowledgeFactStatus.NotValidated, fact.RuntimeStatus);
            Assert.True(fact.RequiresRuntimeValidation);
            Assert.NotNull(fact.Provenance);
            Assert.Equal(report.Sha256, fact.Provenance!.PackageHash);
            Assert.Equal(producerRevision, fact.Provenance.Revision);
            Assert.Equal(pjprojectRevision, fact.Provenance.PjprojectRevision);
            Assert.True(
                fact.Provenance.ArtifactPath is not null ||
                fact.Provenance.Kind == ProvenanceKind.RepositorySource && fact.Provenance.SourceReference is not null);
            Assert.NotNull(fact.Provenance.SourceLine);
        });
    }

    private static void AssertLifecycleAudit(PackageExtractionResult extraction, BaselineReport report)
    {
        Assert.True(report.LifecycleSourceFilesConsidered > 0);
        Assert.Equal(report.LifecycleSourceFilesConsidered,
            report.LifecycleManagedSourceFilesConsidered +
            report.LifecycleNativeSourceFilesConsidered +
            report.LifecycleNativeHeaderFilesConsidered);
        Assert.Equal(
            report.LifecycleAuditCandidatesDiscovered,
            report.LifecycleAuditCandidatesMatched + report.LifecycleAuditCandidatesUnparsed);
        Assert.True(report.LifecyclePjprojectHeadersConsidered > 0);
        Assert.True(report.LifecyclePjprojectImplementationsConsidered > 0);
        Assert.InRange(
            report.LifecycleRepositorySourceFilesConsidered + report.LifecycleRepositorySourceFilesMissing,
            Math.Max(report.LifecyclePjprojectHeadersConsidered, report.LifecyclePjprojectImplementationsConsidered),
            report.LifecyclePjprojectHeadersConsidered + report.LifecyclePjprojectImplementationsConsidered);
        Assert.All(extraction.LifecycleFacts.Where(fact => fact.Provenance?.Kind == ProvenanceKind.RepositorySource), fact =>
        {
            Assert.Equal(report.Version == "2.17.0.5"
                    ? "5a457451fa2712ba18e12b01738e8ff3af2b26fd"
                    : "bd4a7189d83d94237b6f42f3b8274664dbe6ff94",
                fact.Provenance!.PjprojectRevision);
        });
    }

    private static async Task<string> ArchiveRepositoryAsync(
        string repositoryRoot,
        string revision,
        string relativePath,
        string temporaryParent)
    {
        Directory.CreateDirectory(temporaryParent);
        var archivePath = Path.Combine(temporaryParent, $"producer-{revision}.tar");
        var outputDirectory = Path.Combine(temporaryParent, $"producer-{revision}");
        Directory.CreateDirectory(outputDirectory);

        using var process = Process.Start(new ProcessStartInfo
        {
            FileName = "git",
            Arguments = "-C \"" + repositoryRoot + "\" archive --format=tar " + revision + " -- \"" + relativePath + "\"",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        }) ?? throw new InvalidOperationException("Unable to start git archive for the producer revision.");

        await using (var archive = File.Create(archivePath))
        {
            await process.StandardOutput.BaseStream.CopyToAsync(archive);
        }
        await process.WaitForExitAsync(TestContext.Current.CancellationToken);
        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException(await process.StandardError.ReadToEndAsync(TestContext.Current.CancellationToken));
        }

        await using (var archiveStream = File.OpenRead(archivePath))
        {
            await TarFile.ExtractToDirectoryAsync(archiveStream, outputDirectory, overwriteFiles: true, TestContext.Current.CancellationToken);
        }
        File.Delete(archivePath);
        return outputDirectory;
    }

    private static async Task DownloadPackageAsync(HttpClient httpClient, string storageDirectory, string version)
    {
        var destinationDirectory = Path.Combine(storageDirectory, "libpjsua2maui", version);
        var destination = Path.Combine(destinationDirectory, $"libpjsua2maui.{version}.nupkg");
        if (File.Exists(destination))
        {
            return;
        }

        Directory.CreateDirectory(destinationDirectory);
        var uri = $"https://api.nuget.org/v3-flatcontainer/libpjsua2maui/{version}/libpjsua2maui.{version}.nupkg";
        using var response = await httpClient.GetAsync(uri, HttpCompletionOption.ResponseHeadersRead);
        response.EnsureSuccessStatusCode();
        await using var source = await response.Content.ReadAsStreamAsync();
        await using var target = new FileStream(destination, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        await source.CopyToAsync(target);
    }

    private static async Task<string> ArchiveLegacyPjprojectAsync(string pjprojectRoot, string temporaryParent)
    {
        var archivePath = Path.Combine(temporaryParent, $"pjproject-legacy-{Guid.NewGuid():N}.tar");
        var outputDirectory = Path.Combine(temporaryParent, $"pjproject-legacy-{Guid.NewGuid():N}");
        Directory.CreateDirectory(outputDirectory);

        using var process = Process.Start(new ProcessStartInfo
        {
            FileName = "git",
            Arguments = "-C \"" + pjprojectRoot + "\" archive --format=tar 5a457451fa2712ba18e12b01738e8ff3af2b26fd pjsip/include/pjsua2 pjsip/src/pjsua2",
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            UseShellExecute = false,
            CreateNoWindow = true
        }) ?? throw new InvalidOperationException("Unable to start git archive.");

        await using (var archive = File.Create(archivePath))
        {
            await process.StandardOutput.BaseStream.CopyToAsync(archive);
        }
        await process.WaitForExitAsync(TestContext.Current.CancellationToken);
        if (process.ExitCode != 0)
        {
            throw new InvalidOperationException(await process.StandardError.ReadToEndAsync(TestContext.Current.CancellationToken));
        }

        await using (var archiveStream = File.OpenRead(archivePath))
        {
            await TarFile.ExtractToDirectoryAsync(archiveStream, outputDirectory, overwriteFiles: true, TestContext.Current.CancellationToken);
        }
        File.Delete(archivePath);
        return outputDirectory;
    }

    private static string FindRepositoryRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);
        while (current is not null)
        {
            if (Directory.Exists(Path.Combine(current.FullName, "lib", "lib", "pjproject")))
            {
                return current.FullName;
            }
            current = current.Parent;
        }
        return AppContext.BaseDirectory;
    }

    private static void DeleteIfPresent(string path)
    {
        if (Directory.Exists(path))
        {
            Directory.Delete(path, recursive: true);
        }
    }

    private sealed record BaselineReport(
        string Version,
        string Sha256,
        int EntryCount,
        IReadOnlyList<string> Tfms,
        IReadOnlyList<string> NativeRids,
        IReadOnlyList<string> Architectures,
        int AssemblyCount,
        int SourceEntryCount,
        int NativeArtifactCount,
        int PInvokeDeclarationCount,
        int ManagedTypeCount,
        int ManagedMemberCount,
        int LifecycleTypeCount,
        int LifecycleTypesInspected,
        int LifecycleCandidatesDiscovered,
        int LifecycleCandidatesInspected,
        int LifecycleEstablished,
        int LifecyclePartial,
        int LifecycleUnknown,
        int LifecycleUnparsed,
        int LifecycleNotApplicable,
        int LifecycleRuntimeNotValidated,
        int LifecycleSourceFilesConsidered,
        int LifecycleManagedSourceFilesConsidered,
        int LifecycleNativeSourceFilesConsidered,
        int LifecycleNativeHeaderFilesConsidered,
        int LifecycleAuditCandidatesDiscovered,
        int LifecycleAuditCandidatesMatched,
        int LifecycleAuditCandidatesUnparsed,
        int LifecyclePjprojectHeadersConsidered,
        int LifecyclePjprojectImplementationsConsidered,
        int LifecycleRepositorySourceFilesConsidered,
        int LifecycleRepositorySourceFilesMissing,
        int LifecycleFactCount,
        int EstablishedRelations,
        int PartialRelations,
        int UnknownRelations,
        int ConflictingRelations,
        IReadOnlyList<NativeEvidenceReport> NativeEvidence);

    private sealed record NativeEvidenceReport(
        string ArtifactPath,
        string Platform,
        string? TargetFramework,
        string? RuntimeIdentifier,
        string? Architecture,
        string Status,
        string? GapReason);
}
