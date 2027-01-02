using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Phoney.Tests.Repository;

/// <summary>
/// How every project builds, restores, versions and packs: shared settings in the two root files, code style and the newest analyzers
/// enforced by the build, lock files checked in CI, the public API tracked, versions from git tags, package validation against the last
/// release, and packages only from <c>src/</c>.
/// </summary>
public sealed partial class BuildConfigurationTests
{
    [Test]
    [Arguments("LangVersion", "latest")]
    [Arguments("Nullable", "enable")]
    [Arguments("TreatWarningsAsErrors", "true")]
    [Arguments("EnforceCodeStyleInBuild", "true")]
    [Arguments("AnalysisLevel", "latest")]
    [Arguments("Deterministic", "true")]
    [Arguments("ManagePackageVersionsCentrally", "true")]
    [Arguments("RestorePackagesWithLockFile", "true")]
    public void Shared_build_settings_are_set_once_for_every_project(string property, string value)
    {
        Unconditional(BuildProps(), property).ShouldBe(value, $"Set <{property}>{value}</{property}> in Directory.Build.props, not per project.");
        ProjectFiles().Where(p => Unconditional(p.Document, property) is not null).Select(p => p.Path)
            .ShouldBeEmpty($"{property} is a shared setting; remove it from these projects.");
    }

    [Test]
    [Arguments("ContinuousIntegrationBuild", "true")]
    [Arguments("RestoreLockedMode", "true")]
    public void Ci_builds_are_reproducible_and_restore_only_what_the_lock_files_name(string property, string value)
    {
        var set = Properties(BuildProps(), property).Where(p => p.Value == value).ShouldHaveSingleItem($"Directory.Build.props turns {property} on once, for GitHub Actions only.");

        Condition(set).ShouldBe("'$(GITHUB_ACTIONS)' == 'true'", $"{property} only in CI, so local builds keep real source paths and may update lock files.");
    }

    [Test]
    [Arguments("Authors")]
    [Arguments("Copyright")]
    [Arguments("PackageLicenseExpression")]
    [Arguments("PackageProjectUrl")]
    [Arguments("RepositoryUrl")]
    [Arguments("RepositoryType")]
    [Arguments("PackageTags")]
    [Arguments("PackageReadmeFile")]
    [Arguments("PackageIcon")]
    [Arguments("PackageReleaseNotes")]
    [Arguments("PublishRepositoryUrl")]
    [Arguments("EmbedUntrackedSources")]
    [Arguments("IncludeSymbols")]
    [Arguments("SymbolPackageFormat")]
    public void Package_metadata_and_symbols_are_shared_by_every_package(string property)
    {
        Unconditional(BuildProps(), property).ShouldNotBeNullOrWhiteSpace($"Set {property} in Directory.Build.props.");
    }

    [Test]
    public void Packages_link_their_repository_releases_and_symbols()
    {
        var props = BuildProps();

        Unconditional(props, "RepositoryType").ShouldBe("git");
        Unconditional(props, "PackageReleaseNotes").ShouldBe("https://github.com/Quattordici/Phoney/releases");
        Unconditional(props, "SymbolPackageFormat").ShouldBe("snupkg");
    }

    [Test]
    public void Only_projects_under_src_are_packed()
    {
        Unconditional(BuildProps(), "IsPackable").ShouldBe("false", "Projects don't pack unless they say so.");

        var packable = ProjectFiles().Where(p => Unconditional(p.Document, "IsPackable") == "true").Select(p => p.Path).ToList();

        packable.ShouldNotBeEmpty();
        packable.Where(path => !path.StartsWith("src/", StringComparison.Ordinal)).ShouldBeEmpty("Tests, samples, benchmarks and tools never ship.");
    }

    [Test]
    public void Package_versions_live_in_directory_packages_props_only()
    {
        var pinned = ProjectFiles()
            .SelectMany(p => p.Document.Descendants("PackageReference").Where(r => r.Attribute("Version") is not null).Select(r => $"{p.Path}: {r.Attribute("Include")?.Value}"));

        pinned.ShouldBeEmpty("Add a <PackageVersion> to Directory.Packages.props instead (VersionOverride only for the floor switch).");
    }

    [Test]
    public void Every_project_outside_tests_has_a_committed_lock_file()
    {
        var tracked = RepositoryFiles.Tracked().ToHashSet(StringComparer.Ordinal);

        var missing = ProjectFiles()
            .Where(p => !p.Path.StartsWith("tests/", StringComparison.Ordinal))
            .Select(p => $"{Path.GetDirectoryName(p.Path)!.Replace('\\', '/')}/packages.lock.json")
            .Where(lockFile => !tracked.Contains(lockFile));

        missing.ShouldBeEmpty("Run `dotnet restore` and commit the packages.lock.json it writes; CI restores in locked mode.");
    }

    [Test]
    public void Test_projects_have_no_lock_file_because_their_targets_and_versions_change_with_the_run()
    {
        // Tests target the newest .NET locally and every supported one in CI, and -p:TestAgainstFloors=true swaps the framework versions,
        // so one lock file can't describe them; see the condition next to RestorePackagesWithLockFile.
        RepositoryFiles.Tracked().Where(path => path.StartsWith("tests/", StringComparison.Ordinal) && path.EndsWith("/packages.lock.json", StringComparison.Ordinal))
            .ShouldBeEmpty();
        var off = Properties(BuildProps(), "RestorePackagesWithLockFile").Where(p => p.Value == "false").ShouldHaveSingleItem();
        Condition(off).ShouldNotBeNull().ShouldContain("StartsWith('tests')");
    }

    [Test]
    public void Every_package_tracks_its_public_api()
    {
        var sourceProps = RepositoryFiles.Read("src", "Directory.Build.props");
        sourceProps.ShouldContain("Microsoft.CodeAnalysis.PublicApiAnalyzers");

        var tracked = RepositoryFiles.Tracked().ToHashSet(StringComparer.Ordinal);
        var missing = ProjectFiles()
            .Where(p => Unconditional(p.Document, "IsPackable") == "true")
            .SelectMany(p => new[] { "PublicAPI.Shipped.txt", "PublicAPI.Unshipped.txt" }.Select(file => $"{Path.GetDirectoryName(p.Path)!.Replace('\\', '/')}/{file}"))
            .Where(file => !tracked.Contains(file));

        missing.ShouldBeEmpty("A package's public API is listed in PublicAPI.Shipped.txt (released) and PublicAPI.Unshipped.txt (since the last release).");
    }

    [Test]
    [Arguments("Microsoft.CodeAnalysis.BannedApiAnalyzers")]
    [Arguments("Phoney.DevAnalyzers")]
    public void Library_code_keeps_its_own_analyzers(string analyzer)
    {
        RepositoryFiles.Read("src", "Directory.Build.props").ShouldContain(analyzer);
    }

    [Test]
    public void Versions_come_from_git_tags()
    {
        var sourceProps = XDocument.Parse(RepositoryFiles.Read("src", "Directory.Build.props"));

        sourceProps.Descendants("PackageReference").Select(r => r.Attribute("Include")?.Value).ShouldContain("MinVer");
        Unconditional(sourceProps, "MinVerTagPrefix").ShouldBe("v", "Release tags are v1.2.3.");

        var ci = RepositoryFiles.Read(".github", "workflows", "ci.yml");
        ci.ShouldNotContain("-p:Version=", customMessage: "MinVer reads the version from the tag; a Version property would override it.");
        PackJob(ci).ShouldContain("fetch-depth: 0", customMessage: "MinVer needs the history to find the nearest tag.");
    }

    [Test]
    public void Packages_are_validated_against_the_last_release()
    {
        var sourceProps = XDocument.Parse(RepositoryFiles.Read("src", "Directory.Build.props"));

        Unconditional(sourceProps, "EnablePackageValidation").ShouldBe("true");
        StableVersion().IsMatch(Unconditional(sourceProps, "PackageValidationBaselineVersion") ?? "")
            .ShouldBeTrue("The baseline is the last stable release, such as 1.8.2; raise it after each release.");
    }

    private static string PackJob(string ci)
    {
        var start = ci.IndexOf("\n  pack:", StringComparison.Ordinal);
        start.ShouldBeGreaterThan(0, "ci.yml has a pack job.");
        var end = ci.IndexOf("\n  publish:", start, StringComparison.Ordinal);
        return end < 0 ? ci[start..] : ci[start..end];
    }

    private static XDocument BuildProps() => XDocument.Parse(RepositoryFiles.Read("Directory.Build.props"));

    private static IEnumerable<(string Path, XDocument Document)> ProjectFiles() =>
        RepositoryFiles.Tracked()
            .Where(path => path.EndsWith(".csproj", StringComparison.Ordinal))
            .Select(path => (path, XDocument.Parse(RepositoryFiles.Read(path))));

    private static IEnumerable<XElement> Properties(XDocument document, string name) =>
        document.Root!.Elements("PropertyGroup").SelectMany(group => group.Elements(name));

    /// <summary>The value of a property that is set without a condition, on itself or on its group.</summary>
    private static string? Unconditional(XDocument document, string name) =>
        Properties(document, name).LastOrDefault(p => Condition(p) is null)?.Value;

    private static string? Condition(XElement property) =>
        property.Attribute("Condition")?.Value ?? property.Parent?.Attribute("Condition")?.Value;

    [GeneratedRegex(@"^\d+\.\d+\.\d+$")]
    private static partial Regex StableVersion();
}
