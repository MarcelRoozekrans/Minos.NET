using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace Minos.Docs.Tests;

public sealed partial class ReadmeLinkTests
{
    private const string Site = "https://marcelroozekrans.github.io/Minos.NET";
    // The bronze 192 px raster of the Minos mark. A PNG, because the mark's SVGs paint in currentColor, which an image
    // renders black on GitHub's dark theme, and nuget.org renders no raw HTML that could swap in a dark variant.
    private const string Logo = "https://raw.githubusercontent.com/MarcelRoozekrans/Minos.NET/main/assets/brand/icon-192.png";

    private static readonly string[] ReadmeLines = File.ReadAllLines(Path.Combine(PublishedPages.Root, "README.md"));

    /// <summary>
    /// The route Docusaurus serves a page at. A folder's index is decided by the file name, not the id: <c>index</c>,
    /// <c>README</c> or a file named after its folder serves at the folder's route. Any other page serves at its folder
    /// plus its front-matter id. A <c>slug</c> starting with <c>/</c> is the route as written, and any other slug
    /// resolves against the folder.
    /// </summary>
    public static string Route(string folder, string fileName, IReadOnlyDictionary<string, string> frontMatter)
    {
        var prefix = folder.Length == 0 ? string.Empty : "/" + folder;
        if (frontMatter.TryGetValue("slug", out var slug))
        {
            return slug.StartsWith('/') ? slug : $"{prefix}/{slug}";
        }

        var name = Path.GetFileNameWithoutExtension(fileName);
        var leaf = folder[(folder.LastIndexOf('/') + 1)..];
        var isIndex = string.Equals(name, "index", StringComparison.OrdinalIgnoreCase)
            || string.Equals(name, "README", StringComparison.OrdinalIgnoreCase)
            || (leaf.Length > 0 && string.Equals(name, leaf, StringComparison.OrdinalIgnoreCase));
        if (isIndex)
        {
            return prefix.Length == 0 ? "/" : prefix;
        }

        return $"{prefix}/{frontMatter["id"]}";
    }

    [Theory]
    [InlineData("", "getting-started.md", "getting-started", "/", "/")]
    [InlineData("", "diagnostics.md", "diagnostics", null, "/diagnostics")]
    [InlineData("", "question-sets-at-run-time.md", "question-sets-at-run-time", null, "/question-sets-at-run-time")]
    [InlineData("patterns", "index.md", "patterns", null, "/patterns")]
    [InlineData("patterns", "fan-out.md", "fan-out", null, "/patterns/fan-out")]
    [InlineData("patterns", "composite-scoring.md", "composite-scoring", null, "/patterns/composite-scoring")]
    [InlineData("patterns", "index.md", "overview", null, "/patterns")]
    [InlineData("patterns", "patterns.md", "overview", null, "/patterns")]
    [InlineData("patterns", "README.md", "overview", null, "/patterns")]
    [InlineData("patterns", "Patterns.md", "overview", null, "/patterns")]
    [InlineData("patterns", "fan-out.md", "fan-out", "wide", "/patterns/wide")]
    [InlineData("", "diagnostics.md", "diagnostics", "rules", "/rules")]
    [InlineData("patterns", "fan-out.md", "fan-out", "/elsewhere/fan-out", "/elsewhere/fan-out")]
    public void Route_FollowsTheRoutesDocusaurusEmitted(string folder, string fileName, string id, string? slug, string expected)
    {
        var frontMatter = new Dictionary<string, string>(StringComparer.Ordinal) { ["id"] = id };
        if (slug is not null)
        {
            frontMatter["slug"] = slug;
        }

        Assert.Equal(expected, Route(folder, fileName, frontMatter));
    }

    [Fact]
    public void Anchors_CanLeaveOutTheH1()
    {
        string[] lines = ["# Title", "## One", "### Two", "## One"];

        Assert.Equal(["title", "one", "two", "one-1"], Markdown.Anchors(lines));
        Assert.Equal(["one", "two", "one-1"], Markdown.Anchors(lines, minLevel: 2));
    }

    /// <summary>The root README and every package README, which nuget.org shows as the package page.</summary>
    public static TheoryData<string> Readmes()
    {
        var data = new TheoryData<string> { "README.md" };
        foreach (var path in Directory.EnumerateFiles(Path.Combine(PublishedPages.Root, "src"), "README.md", SearchOption.AllDirectories).Order(StringComparer.Ordinal))
        {
            data.Add(Path.GetRelativePath(PublishedPages.Root, path).Replace('\\', '/'));
        }

        return data;
    }

    // Every site URL, as a link target or bare in the text. The site sets trailingSlash: false, so a page URL with a
    // trailing slash is a 404 there.
    [Theory]
    [MemberData(nameof(Readmes))]
    public void EverySiteUrl_ResolvesToAPublishedPageAndAnchor(string readme)
    {
        var problems = SiteUrlProblems(readme, File.ReadAllLines(Path.Combine(PublishedPages.Root, readme)), out var count);

        if (string.Equals(readme, "README.md", StringComparison.Ordinal))
        {
            Assert.True(count > 0, "The README links no page of the site.");
        }

        Assert.Empty(problems);
    }

    [Theory]
    [InlineData("See " + Site + "/extensions-ai-decisions/ for more.", "ends in a slash")]
    [InlineData("[x](" + Site + "/nope)", "not the route")]
    [InlineData("[x](" + Site + "/pipeline#nope)", "no h2 to h6")]
    [InlineData("[x](" + Site + "/extensions-ai-decisions#microsoft-extensions-ai-decisions).", "no h2 to h6")]
    public void SiteUrlProblems_ReportABrokenUrl(string line, string expected)
    {
        var problems = SiteUrlProblems("README.md", [line], out _);

        Assert.Contains(expected, Assert.Single(problems), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("The docs at " + Site + "/extensions-ai-decisions describe it.")]
    [InlineData("[x](" + Site + "/pipeline#upgrading-to-10)")]
    [InlineData("[x](" + Site + "/) and " + Site + ".")]
    public void SiteUrlProblems_AcceptAPublishedPage(string line) =>
        Assert.Empty(SiteUrlProblems("README.md", [line], out _));

    private static List<string> SiteUrlProblems(string readme, IReadOnlyCollection<string> lines, out int count)
    {
        var routes = PageRoutes();
        var problems = new List<string>();
        count = 0;
        foreach (var (line, text) in Markdown.Prose(lines))
        {
            foreach (Match match in SiteUrl().Matches(text))
            {
                count++;
                var target = match.Value.TrimEnd('.', ',', ';', ':');
                var (path, anchor) = Split(target);
                if (!string.Equals(path, "/", StringComparison.Ordinal) && target.Split('#')[0].EndsWith('/'))
                {
                    problems.Add($"{readme}:{line}: {target} ends in a slash; the site sets trailingSlash: false, so it is a 404.");
                }
                else if (!routes.TryGetValue(path, out var page))
                {
                    problems.Add($"{readme}:{line}: {target} is not the route of a published page.");
                }
                else if (anchor.Length > 0 && !Markdown.Anchors(File.ReadAllLines(Path.Combine(PublishedPages.Root, page)), minLevel: 2).Contains(anchor))
                {
                    problems.Add($"{readme}:{line}: {target} has no h2 to h6 heading with the id {anchor} in {page}.");
                }
            }
        }

        return problems;
    }

    [Fact]
    public void TheReadme_LinksEveryPublishedPageOnce()
    {
        var routes = PageRoutes();

        // The Documentation section is the list of pages. The site's root is Getting started, so the intro sentence
        // and the Install note may link it as well; only the bullets count.
        var linked = DocumentationBullets()
            .SelectMany(bullet => Markdown.Links([bullet]))
            .Where(l => l.Target.StartsWith(Site, StringComparison.Ordinal))
            .Select(l => Split(l.Target).Path)
            .ToList();

        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var target in linked)
        {
            counts[target] = counts.GetValueOrDefault(target) + 1;
        }

        var problems = new List<string>();
        foreach (var (route, page) in routes)
        {
            var times = counts.GetValueOrDefault(route);
            if (times != 1)
            {
                problems.Add($"{page} ({route}) is linked {times} times in the Documentation list; the README links each page once.");
            }
        }

        Assert.Empty(problems);
    }

    [Fact]
    public void TheReadme_HasNoRelativeOrRepositoryLinksToTheGuide()
    {
        var problems = Markdown.Links(ReadmeLines)
            .Where(l => l.Target.StartsWith("docs/", StringComparison.Ordinal)
                || l.Target.StartsWith("./docs/", StringComparison.Ordinal)
                || IsGuideInRepository(l.Target))
            .Select(l => $"README.md:{l.Line}: {l.Target} links the guide through the repository; link the site.")
            .ToList();

        Assert.Empty(problems);
    }

    [Fact]
    public void TheReadme_ShowsItsLogoAsAMarkdownImageAtTheAbsoluteRawUrl()
    {
        var images = ReadmeLines
            .Select(line => LogoImage().Match(line))
            .Where(m => m.Success)
            .Select(m => m.Groups["src"].Value)
            .ToList();

        Assert.Equal([Logo], images);
    }

    [Fact]
    public void TheLogo_IsAFileInTheRepository()
    {
        const string Prefix = "https://raw.githubusercontent.com/MarcelRoozekrans/Minos.NET/main/";
        Assert.StartsWith(Prefix, Logo, StringComparison.Ordinal);
        Assert.True(File.Exists(Path.Combine(PublishedPages.Root, Logo[Prefix.Length..])), $"{Logo} names no file in the repository.");
    }

    // The title, then the one-line note on the name, as in Thalos.NET.
    [Fact]
    public void TheReadme_OpensWithTheTitleAndTheNoteOnTheName()
    {
        var lines = ReadmeLines.Where(l => l.Length > 0).Take(2).ToArray();

        Assert.Equal(["# Minos", "> Named after Minos, the judge of the dead in Greek myth."], lines);
    }

    // The longer story of the name, as in Daedalus.NET, sits just before the licence.
    [Fact]
    public void TheReadme_ExplainsTheNameBeforeTheLicense()
    {
        var headings = ReadmeLines.Where(l => l.StartsWith("## ", StringComparison.Ordinal)).ToList();

        Assert.Equal(["## About the name", "## License"], headings.TakeLast(2));
    }

    // nuget.org shows a package README with raw HTML switched off, so a tag would appear as literal text.
    [Fact]
    public void TheReadme_HasNoRawHtmlOutsideCode()
    {
        var problems = Markdown.Prose(ReadmeLines)
            .Select(l => (l.Number, Text: CodeSpan().Replace(l.Text, string.Empty)))
            .Where(l => HtmlTag().IsMatch(l.Text))
            .Select(l => $"README.md:{l.Number}: {l.Text.Trim()} holds a raw HTML tag; use Markdown.")
            .ToList();

        Assert.Empty(problems);
    }

    // The README is packed into the NuGet package, and nuget.org cannot resolve a relative path.
    [Fact]
    public void EveryReadmeLink_IsAbsolute()
    {
        var problems = Markdown.Links(ReadmeLines)
            .Where(l => !l.Target.StartsWith("https://", StringComparison.Ordinal)
                && !l.Target.StartsWith("http://", StringComparison.Ordinal)
                && !l.Target.StartsWith('#'))
            .Select(l => $"README.md:{l.Line}: {l.Target} is not an absolute http or https URL.")
            .ToList();

        Assert.Empty(problems);
    }

    [Fact]
    public void TheDocumentationBullets_FollowTheSidebarAndTitleEachPage()
    {
        var routes = PageRoutes();
        var bullets = DocumentationBullets()
            .Select(b => BulletLink().Match(b))
            .ToList();
        Assert.All(bullets, m => Assert.True(m.Success, "A Documentation bullet is not '- [title](url): summary'."));

        var problems = new List<string>();
        var order = new List<string>();
        foreach (ref readonly var bullet in CollectionsMarshal.AsSpan(bullets))
        {
            var route = Split(bullet.Groups["url"].Value).Path;
            order.Add(route);
            if (routes.TryGetValue(route, out var page))
            {
                var title = PublishedPages.FrontMatter(page)["title"];
                if (!string.Equals(bullet.Groups["text"].Value, title, StringComparison.Ordinal))
                {
                    problems.Add($"{page}: the bullet text '{bullet.Groups["text"].Value}' is not the title '{title}'.");
                }
            }
        }

        Assert.Empty(problems);
        Assert.Equal(SidebarOrder(routes), order);
    }

    // Top-level pages and folders sort by sidebar_position and the folder's _category_.json position. Inside a
    // folder the pages sort by their own sidebar_position, so the index page, at 1, leads its folder.
    private static List<string> SidebarOrder(Dictionary<string, string> routes) =>
        [.. routes
            .Select(r => (Route: r.Key, Key: SidebarKey(r.Value)))
            .OrderBy(r => r.Key.Top)
            .ThenBy(r => r.Key.Inner)
            .Select(r => r.Route)];

    private static (int Top, int Inner) SidebarKey(string page)
    {
        var position = int.Parse(PublishedPages.FrontMatter(page)["sidebar_position"], System.Globalization.CultureInfo.InvariantCulture);
        var folder = Path.GetDirectoryName(page["docs/".Length..])!.Replace('\\', '/');
        if (folder.Length == 0)
        {
            return (position, 0);
        }

        Assert.DoesNotContain('/', folder);
        var category = File.ReadAllText(Path.Combine(PublishedPages.Root, "docs", folder, "_category_.json"));
        var top = int.Parse(CategoryPosition().Match(category).Groups["position"].Value, System.Globalization.CultureInfo.InvariantCulture);
        return (top, position);
    }

    // A repository link into docs/ is a guide link unless it points at an unpublished folder, such as the roadmap in planning/.
    private static bool IsGuideInRepository(string target)
    {
        var match = GuideInRepository().Match(target);
        return match.Success && !PublishedPages.IsUnpublished(match.Groups["path"].Value);
    }

    private static List<string> DocumentationBullets()
    {
        var start = Array.FindIndex(ReadmeLines, l => string.Equals(l, "## Documentation", StringComparison.Ordinal));
        Assert.True(start >= 0, "The README has no Documentation section.");
        return [.. ReadmeLines.Skip(start + 1).TakeWhile(l => !l.StartsWith("## ", StringComparison.Ordinal)).Where(l => l.StartsWith("- ", StringComparison.Ordinal))];
    }

    private static (string Path, string Anchor) Split(string target)
    {
        var rest = target[Site.Length..];
        var hash = rest.IndexOf('#', StringComparison.Ordinal);
        var path = hash < 0 ? rest : rest[..hash];
        return (path.Length == 0 ? "/" : path.TrimEnd('/') is { Length: > 0 } trimmed ? trimmed : "/", hash < 0 ? string.Empty : rest[(hash + 1)..]);
    }

    private static Dictionary<string, string> PageRoutes()
    {
        var routes = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var page in PublishedPages.All)
        {
            var folder = Path.GetDirectoryName(page["docs/".Length..])!.Replace('\\', '/');
            var route = Route(folder, Path.GetFileName(page), PublishedPages.FrontMatter(page));
            Assert.True(routes.TryAdd(route, page), $"{page} and {routes.GetValueOrDefault(route)} share the route {route}.");
        }

        return routes;
    }

    [GeneratedRegex(@"https://marcelroozekrans\.github\.io/Minos\.NET(?![A-Za-z0-9_-]|\.[A-Za-z0-9])[^\s)\]>""'`]*", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex SiteUrl();

    [GeneratedRegex(@"^https://github\.com/[^/]+/[^/]+/(?:blob|tree)/[^/]+/docs/(?<path>.*)$", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex GuideInRepository();

    [GeneratedRegex(@"^!\[Minos\]\((?<src>[^)]+)\)$", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex LogoImage();

    [GeneratedRegex(@"`[^`]*`", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CodeSpan();

    [GeneratedRegex(@"<[A-Za-z/][^>]*>", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex HtmlTag();

    [GeneratedRegex(@"^- \[(?<text>[^\]]+)\]\((?<url>[^)]+)\)", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex BulletLink();

    [GeneratedRegex(@"""position""\s*:\s*(?<position>[0-9]+)", RegexOptions.None, matchTimeoutMilliseconds: 1000)]
    private static partial Regex CategoryPosition();
}
