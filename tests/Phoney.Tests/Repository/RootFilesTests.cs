using System.Text.Json;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Phoney.Tests.Repository;

/// <summary>
/// The files at the root of the repository that make every clone build, restore and diff the same way: the SDK template's .gitignore,
/// line endings normalised by .gitattributes, one pinned SDK, nuget.org as the only package source, the unmodified license, and a README
/// that also reads well on nuget.org, where it ships inside the package.
/// </summary>
public sealed partial class RootFilesTests
{
    private const string NuGetOrg = "https://api.nuget.org/v3/index.json";

    [Test]
    public void Gitignore_is_the_dotnet_sdk_template()
    {
        var gitignore = RepositoryFiles.Read(".gitignore");

        gitignore.ShouldContain("Get latest from `dotnet new gitignore`", customMessage: "Regenerate .gitignore with `dotnet new gitignore --force` and add Phoney's own entries at the end.");
        gitignore.ShouldContain("[Bb]in/");
        gitignore.ShouldContain("[Oo]bj/");
    }

    [Test]
    public void Nothing_tracked_is_ignored_os_clutter()
    {
        RepositoryFiles.Tracked()
            .Where(path => Path.GetFileName(path) is ".DS_Store" or "Thumbs.db" or "desktop.ini")
            .ShouldBeEmpty("These are Finder and Explorer metadata; .gitignore ignores them, so remove them with `git rm --cached`.");
    }

    [Test]
    public void Gitattributes_normalises_line_endings()
    {
        AttributeLines().ShouldContain("* text=auto");
    }

    [Test]
    public void Gitattributes_marks_every_binary_file_in_the_repository_as_binary()
    {
        var binary = AttributeLines()
            .Select(line => line.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            .Where(parts => parts.Length > 1 && parts[1..].Contains("binary", StringComparer.Ordinal) && parts[0].StartsWith("*.", StringComparison.Ordinal))
            .Select(parts => parts[0][1..])
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var unmarked = RepositoryFiles.Tracked()
            .Select(path => Path.Combine(RepositoryFiles.Root, path))
            .Where(path => File.Exists(path) && IsBinary(path))
            .Select(path => Path.GetExtension(path))
            .Where(extension => !binary.Contains(extension))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Order(StringComparer.Ordinal);

        unmarked.ShouldBeEmpty("Add `*<extension> binary` to .gitattributes, so git never converts its line endings or shows it as a text diff.");
    }

    [Test]
    public void Global_json_pins_the_sdk_and_rolls_forward_to_newer_feature_bands_only()
    {
        using var json = JsonDocument.Parse(RepositoryFiles.Read("global.json"));
        var sdk = json.RootElement.GetProperty("sdk");

        SdkVersion().IsMatch(sdk.GetProperty("version").GetString()!).ShouldBeTrue("global.json names one exact SDK, such as 11.0.101.");
        sdk.GetProperty("rollForward").GetString().ShouldBe("latestFeature");
    }

    [Test]
    public void Nuget_config_restores_from_nuget_org_only()
    {
        var sources = NuGetConfig().Element("packageSources")!.Elements().ToList();

        sources.Count.ShouldBe(2);
        sources[0].Name.LocalName.ShouldBe("clear", "A <clear /> first keeps sources from machine and user configs out.");
        sources[1].Name.LocalName.ShouldBe("add");
        sources[1].Attribute("value")!.Value.ShouldBe(NuGetOrg);
    }

    [Test]
    public void Nuget_config_maps_every_package_to_nuget_org()
    {
        var config = NuGetConfig();
        var key = config.Element("packageSources")!.Elements("add").Single().Attribute("key")!.Value;

        var mapping = config.Element("packageSourceMapping")!.Elements("packageSource").ShouldHaveSingleItem();

        mapping.Attribute("key")!.Value.ShouldBe(key);
        mapping.Elements("package").Select(p => p.Attribute("pattern")!.Value).ShouldBe(["*"]);
    }

    [Test]
    public void License_is_the_unmodified_mit_text()
    {
        var license = Normalise(RepositoryFiles.Read("LICENSE"));
        var copyright = CopyrightLine().Match(license);

        copyright.Success.ShouldBeTrue("LICENSE starts with `MIT License` and one copyright line.");
        license.Replace(copyright.Value, "Copyright (c) <year> <copyright holders>", StringComparison.Ordinal).ShouldBe(Normalise(MitLicense));
        RepositoryFiles.Read("Directory.Build.props").ShouldContain("<PackageLicenseExpression>MIT</PackageLicenseExpression>");
    }

    [Test]
    public void Readme_links_to_contributing_and_the_license()
    {
        var links = Links(RepositoryFiles.Read("README.md")).ToList();

        links.ShouldContain("https://github.com/Quattordici/Phoney/blob/main/CONTRIBUTING.md");
        links.ShouldContain("https://github.com/Quattordici/Phoney/blob/main/LICENSE");
    }

    [Test]
    public void Packed_readmes_have_no_links_that_break_on_nuget_org()
    {
        var readmes = Directory.EnumerateFiles(Path.Combine(RepositoryFiles.Root, "src"), "README.md", SearchOption.AllDirectories)
            .Append(Path.Combine(RepositoryFiles.Root, "README.md"));

        var relative = readmes
            .SelectMany(readme => Links(File.ReadAllText(readme)).Select(link => (Readme: Path.GetRelativePath(RepositoryFiles.Root, readme), Link: link)))
            .Where(l => !l.Link.StartsWith('#') && !l.Link.StartsWith("https://", StringComparison.Ordinal) && !l.Link.StartsWith("mailto:", StringComparison.Ordinal))
            .Select(l => $"{l.Readme}: {l.Link}");

        relative.ShouldBeEmpty("nuget.org renders the packed README without the repository, so link files as https://github.com/Quattordici/Phoney/blob/main/<path>.");
    }

    [Test]
    public void Readme_shows_how_to_install_and_which_frameworks_are_supported()
    {
        var readme = RepositoryFiles.Read("README.md");

        readme.ShouldContain("dotnet add package Phoney");
        readme.ShouldContain("## Quick start");
        readme.ShouldContain("Targets .NET");
    }

    private static IEnumerable<string> Links(string markdown) => MarkdownLink().Matches(markdown).Select(m => m.Groups[1].Value);

    private static List<string> AttributeLines() =>
        [.. RepositoryFiles.Read(".gitattributes").Split('\n').Select(line => line.Trim()).Where(line => line.Length > 0 && !line.StartsWith('#'))];

    private static XElement NuGetConfig() => XDocument.Parse(RepositoryFiles.Read("nuget.config")).Root!;

    /// <summary>Git's own test: a NUL byte in the first 8,000 bytes makes a file binary.</summary>
    private static bool IsBinary(string path)
    {
        Span<byte> head = stackalloc byte[8000];
        using var stream = File.OpenRead(path);
        var read = stream.ReadAtLeast(head, head.Length, throwOnEndOfStream: false);
        return head[..read].Contains((byte)0);
    }

    private static string Normalise(string text) => string.Join('\n', text.ReplaceLineEndings("\n").Trim().Split('\n').Select(line => line.TrimEnd()));

    /// <summary>The MIT license as the Open Source Initiative and SPDX publish it.</summary>
    private const string MitLicense = """
        MIT License

        Copyright (c) <year> <copyright holders>

        Permission is hereby granted, free of charge, to any person obtaining a copy
        of this software and associated documentation files (the "Software"), to deal
        in the Software without restriction, including without limitation the rights
        to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
        copies of the Software, and to permit persons to whom the Software is
        furnished to do so, subject to the following conditions:

        The above copyright notice and this permission notice shall be included in all
        copies or substantial portions of the Software.

        THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
        IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
        FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
        AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
        LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
        OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
        SOFTWARE.
        """;

    [GeneratedRegex(@"^\d+\.\d+\.\d+$")]
    private static partial Regex SdkVersion();

    [GeneratedRegex(@"^Copyright \(c\) \d{4}(-\d{4})? .+$", RegexOptions.Multiline)]
    private static partial Regex CopyrightLine();

    /// <summary>Markdown links and images, <c>[text](target)</c>, not the ones in code.</summary>
    [GeneratedRegex(@"\]\(([^)\s]+)\)")]
    private static partial Regex MarkdownLink();
}
