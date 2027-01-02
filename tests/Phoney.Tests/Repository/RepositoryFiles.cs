using System.Diagnostics;

namespace Phoney.Tests.Repository;

/// <summary>The checked-out repository, for tests that check its docs, projects and workflows.</summary>
internal static class RepositoryFiles
{
    public static readonly string Root = FindRoot();

    public static string Read(params string[] path) => File.ReadAllText(Path.Combine([Root, .. path]));

    /// <summary>The paths git tracks, relative to <see cref="Root"/> and with <c>/</c> separators, so files a clone happens to have don't count.</summary>
    public static IReadOnlyList<string> Tracked()
    {
        var start = new ProcessStartInfo("git", ["ls-files", "-z"])
        {
            WorkingDirectory = Root,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        using var git = Process.Start(start) ?? throw new InvalidOperationException("Could not start git; these tests list the files it tracks.");
        var stderr = git.StandardError.ReadToEndAsync();
        var output = git.StandardOutput.ReadToEnd();
        git.WaitForExit();
        if (git.ExitCode != 0)
            throw new InvalidOperationException($"`git ls-files` failed in {Root}: {stderr.Result}");
        return output.Split('\0', StringSplitOptions.RemoveEmptyEntries);
    }

    private static string FindRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            if (File.Exists(Path.Combine(dir.FullName, "Phoney.slnx")))
                return dir.FullName;
        }
        throw new InvalidOperationException($"No Phoney.slnx above {AppContext.BaseDirectory}; these tests read the repository's files.");
    }
}
