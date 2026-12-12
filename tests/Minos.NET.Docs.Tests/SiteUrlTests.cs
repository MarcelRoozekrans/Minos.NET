using System.Text.RegularExpressions;

namespace Minos.Docs.Tests;

/// <summary>
/// The absolute docs-site URLs in the READMEs, which NuGet shows as package pages. The site sets
/// <c>trailingSlash: false</c>, so <c>/page/</c> is a 404 where <c>/page</c> is not.
/// </summary>
public sealed partial class SiteUrlTests
{
    private const string Site = "https://marcelroozekrans.github.io/Minos.NET";

    public static TheoryData<string> Readmes()
    {
        var data = new TheoryData<string> { "README.md" };
        foreach (var path in Directory.EnumerateFiles(Path.Combine(PublishedPages.Root, "src"), "README.md", SearchOption.AllDirectories))
        {
            data.Add(Path.GetRelativePath(PublishedPages.Root, path).Replace('\\', '/'));
        }

        return data;
    }

    [Fact]
    public void Routes_FollowSlugIndexAndId()
    {
        Assert.Equal(string.Empty, Route("docs/getting-started.md"));
        Assert.Equal("extensions-ai-decisions", Route("docs/extensions-ai-decisions/index.md"));
        Assert.Equal("extensions-ai-decisions/mapping", Route("docs/extensions-ai-decisions/mapping.md"));
        Assert.Equal("pipeline", Route("docs/pipeline.md"));
    }

    [Theory]
    [InlineData(Site + "/extensions-ai-decisions")]
    [InlineData(Site + "/extensions-ai-decisions/mapping")]
    [InlineData(Site + "/pipeline#upgrading-to-10")]
    [InlineData(Site + "/")]
    [InlineData(Site)]
    public void Check_AcceptsAPublishedPage(string url) => Assert.Null(Check(url));

    [Theory]
    [InlineData(Site + "/extensions-ai-decisions/", "trailing slash")]
    [InlineData(Site + "/nope", "no published page")]
    [InlineData(Site + "/pipeline#nope", "no heading")]
    public void Check_RejectsABrokenUrl(string url, string expected) =>
        Assert.Contains(expected, Check(url), StringComparison.Ordinal);

    [Theory]
    [MemberData(nameof(Readmes))]
    public void EverySiteUrl_Resolves(string readme)
    {
        var text = File.ReadAllText(Path.Combine(PublishedPages.Root, readme));
        var problems = new List<string>();
        foreach (Match match in SiteUrl().Matches(text))
        {
            var url = match.Value.TrimEnd('.', ',', ';', ':');
            if (Check(url) is { } problem)
            {
                problems.Add($"{readme}: {url}: {problem}");
            }
        }

        Assert.Empty(problems);
    }

    /// <summary>The route Docusaurus gives a page, without the base URL: an absolute <c>slug</c>, the folder for an index, or the folder and <c>id</c>.</summary>
    internal static string Route(string page)
    {
        var front = PublishedPages.FrontMatter(page);
        if (front.TryGetValue("slug", out var slug) && slug.StartsWith('/'))
        {
            return slug.Trim('/');
        }

        var relative = page["docs/".Length..];
        var directory = Path.GetDirectoryName(relative)!.Replace('\\', '/');
        var name = Path.GetFileNameWithoutExtension(relative);
        if (string.Equals(name, "index", StringComparison.Ordinal))
        {
            return directory;
        }

        var id = front.TryGetValue("id", out var value) ? value : name;
        return directory.Length == 0 ? id : directory + "/" + id;
    }

    internal static string? Check(string url)
    {
        var path = url[Site.Length..];
        var hash = path.IndexOf('#', StringComparison.Ordinal);
        var anchor = hash < 0 ? null : path[(hash + 1)..];
        path = hash < 0 ? path : path[..hash];
        if (path.Length > 1 && path.EndsWith('/'))
        {
            return "has a trailing slash; the site sets trailingSlash: false, so it is a 404.";
        }

        var route = path.Trim('/');
        var page = PublishedPages.All.FirstOrDefault(p => string.Equals(Route(p), route, StringComparison.Ordinal));
        if (page is null)
        {
            return $"no published page has the route /{route}.";
        }

        if (anchor is null)
        {
            return null;
        }

        return Markdown.Anchors(File.ReadAllLines(Path.Combine(PublishedPages.Root, page))).Contains(anchor, StringComparer.Ordinal)
            ? null
            : $"{page} has no heading for #{anchor}.";
    }

    [GeneratedRegex(@"https://marcelroozekrans\.github\.io/Minos\.NET[^\s)\]>""'`]*", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex SiteUrl();
}
