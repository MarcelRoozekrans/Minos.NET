using System.Xml.Linq;

namespace Minos.Extensions.AI.Decisions.Tests;

/// <summary>
/// The decisions adapter ships as a package built against the released Microsoft.Extensions.AI.Abstractions package, so
/// it must be packable and must take the upstream types from that package, never from a locally built assembly.
/// </summary>
public sealed class PackabilityTests
{
    private const string ProjectName = "Minos.NET.Extensions.AI.Decisions";

    [Fact]
    public void TheAdapterProject_IsPackable()
    {
        var project = XDocument.Load(ProjectFile());

        Assert.DoesNotContain(
            project.Descendants("IsPackable"),
            e => string.Equals(e.Value.Trim(), "false", StringComparison.OrdinalIgnoreCase));
    }

    [Fact]
    public void TheAdapterProject_TakesTheUpstreamTypesFromThePackage()
    {
        var project = XDocument.Load(ProjectFile());

        Assert.Contains(
            project.Descendants("PackageReference"),
            e => string.Equals((string?)e.Attribute("Include"), "Microsoft.Extensions.AI.Abstractions", StringComparison.Ordinal));
        Assert.DoesNotContain(project.Descendants("Reference"), e => e.Element("HintPath") is not null);
        Assert.DoesNotContain(project.Descendants("Import"), e => ((string?)e.Attribute("Project"))?.Contains("upstream", StringComparison.OrdinalIgnoreCase) == true);
    }

    private static string ProjectFile()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "Minos.NET.slnx")))
        {
            directory = directory.Parent;
        }

        Assert.NotNull(directory);
        return Path.Combine(directory.FullName, "src", ProjectName, ProjectName + ".csproj");
    }
}
