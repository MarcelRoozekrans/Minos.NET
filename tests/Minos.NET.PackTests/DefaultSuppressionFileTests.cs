namespace Minos.PackTests;

/// <summary>
/// Directory.Build.targets refuses the SDK's default suppression file, <c>CompatibilitySuppressions.xml</c>, wherever
/// package validation runs: with a baseline, with no baselines file, and for a package the baselines file lists as
/// unpublished. The SDK loads that file whenever no per-major file applies, so it would otherwise suppress the
/// compatibility checks. Each case runs the refusal target on a throwaway packable project that imports the repo's
/// Directory.Build.targets.
/// </summary>
public sealed class DefaultSuppressionFileTests : IDisposable
{
    private const string PackageId = "Minos.Probe";

    private readonly string _directory = Directory.CreateTempSubdirectory("minos-suppression-").FullName;

    public DefaultSuppressionFileTests()
    {
        var targets = Path.Combine(FindRepoRoot(), "Directory.Build.targets");
        File.WriteAllText(Path.Combine(_directory, "Directory.Build.targets"), $"<Project><Import Project=\"{targets}\" /></Project>");
        File.WriteAllText(
            Path.Combine(_directory, "Probe.csproj"),
            $"<Project Sdk=\"Microsoft.NET.Sdk\"><PropertyGroup><TargetFramework>net11.0</TargetFramework><PackageId>{PackageId}</PackageId></PropertyGroup></Project>");
    }

    public static TheoryData<string> Baselines => new()
    {
        "none",
        "unpublished",
        "published",
    };

    [Theory]
    [MemberData(nameof(Baselines))]
    public void The_default_suppression_file_fails_the_build(string baselines)
    {
        File.WriteAllText(Path.Combine(_directory, "CompatibilitySuppressions.xml"), "<Suppressions />");

        var (exitCode, output) = RunRefusal(baselines);

        Assert.NotEqual(0, exitCode);
        Assert.Contains("CompatibilitySuppressions.xml is the SDK default suppression file", output, StringComparison.Ordinal);
    }

    [Theory]
    [MemberData(nameof(Baselines))]
    public void Without_the_default_suppression_file_the_build_passes(string baselines)
    {
        var (exitCode, output) = RunRefusal(baselines);

        Assert.True(exitCode == 0, output);
    }

    public void Dispose() => Directory.Delete(_directory, recursive: true);

    private (int ExitCode, string Output) RunRefusal(string baselines)
    {
        List<string> arguments = ["msbuild", Path.Combine(_directory, "Probe.csproj"), "-nologo", "-t:MinosRefuseDefaultSuppressionFile"];
        if (!string.Equals(baselines, "none", StringComparison.Ordinal))
        {
            var entry = string.Equals(baselines, "published", StringComparison.Ordinal)
                ? $"<PropertyGroup Condition=\"'$(PackageId)' == '{PackageId}'\"><PackageValidationBaselineVersion>2.1.4</PackageValidationBaselineVersion></PropertyGroup>"
                : $"<ItemGroup><MinosUnpublishedPackage Include=\"{PackageId}\" /></ItemGroup>";
            var file = Path.Combine(_directory, "baselines.props");
            File.WriteAllText(file, $"<Project>{entry}</Project>");
            arguments.Add($"-p:MinosPackageBaselines={file}");
        }

        var (exitCode, output, error) = DotnetProcess.Run(_directory, TimeSpan.FromMinutes(2), arguments);
        return (exitCode, output + error);
    }

    private static string FindRepoRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "Minos.NET.slnx")))
            {
                return dir.FullName;
            }
        }

        throw new InvalidOperationException("Could not find the repository root.");
    }
}
