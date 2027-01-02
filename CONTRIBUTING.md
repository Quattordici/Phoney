# Contributing to Phoney

Thanks for your interest in contributing! Contributions are welcome through pull requests from forks.

## How to contribute

1. **Open an issue first** for anything beyond a small fix, so we can agree on the approach before you
   spend time on it.
2. **Fork** the repository and create a branch from `main`.
3. Make your change, with tests where it makes sense.
4. Open a **pull request** against `main`.

## Building and testing

```bash
dotnet build -c Release
dotnet test -c Release --no-build
```

Phoney targets every .NET LTS release Microsoft supports plus every stable release after it, named once as `PhoneyTargetFrameworks` in
`Directory.Build.props` (a weekly workflow compares it with Microsoft's release index). The test projects (`tests/*.Tests`, one per package) target the
newest locally and every supported target in CI, where `Phoney.EntityFrameworkCore` is tested against the EF Core release of each. The CI also runs a Native AOT smoke test (`tests/Phoney.AotSmoke`) where trim and AOT warnings
fail the build, so avoid reflection-based patterns in library code.

A few things the build checks for you:

- **Code style.** `.editorconfig` holds the C# style and analyzer severities, and the build enforces the rules set to `warning`, so fix them rather than adding `#pragma` lines.
- **Lock files.** Every project outside `tests/` has a committed `packages.lock.json`. When you add or update a package in `Directory.Packages.props`, run `dotnet restore` and commit the lock files it changes; CI restores in locked mode and fails on a stale one.
- **Public API.** Each package lists its public API in `PublicAPI.Shipped.txt` (released) and `PublicAPI.Unshipped.txt` (since the last release). A new public member needs a line in `PublicAPI.Unshipped.txt`: the build error RS0016 says which, and the IDE's fix adds it.
- **Versions** come from git tags (MinVer): a `v1.2.3` tag builds 1.2.3, any other commit a pre-release after the last tag. Don't set `Version` in a project or on the command line.
- **Breaking changes.** `dotnet pack` compares each package with its last stable release (`PackageValidationBaselineVersion` in `src/Directory.Build.props`) and fails on a removed type, member or target framework.

## Locale data

Locale data under `data/`, `src/Phoney/Resources` and `src/Phoney/Data/Generated` is generated from a
pinned faker.js version by the tools in `tools/`. **Do not edit generated files by hand.** CI re-imports
the data and fails if the committed output differs from a fresh import.

## Documentation

The [README](README.md) is the reference for every feature, and the guides in [`docs/`](docs/README.md) are organised by task. A code example in a guide, the README or a package README is a region of a test in `tests/<project>/Docs/*Examples.cs` (the core examples in `Phoney.Tests`, an add-on's in its own test project), between `// snippet: name` and `// end snippet`, and the guide shows it between `<!-- snippet: name -->` and `<!-- end snippet -->`. To add or change one, edit the test and write it into the guides with:

```bash
PHONEY_UPDATE_DOCS=1 dotnet test --project tests/Phoney.Tests -- --treenode-filter "/*/*/DocExampleTests/*"
```

`DocExampleTests` fails when a guide shows other code than its test runs, or when an example is in no guide.

## Pull request expectations

- Keep pull requests focused; unrelated changes belong in separate PRs.
- All CI checks must pass.
- Pull requests are **squash-merged**, so the PR title becomes the commit message. Please make it clear
  and descriptive.
- Resolve review conversations before asking for a re-review.

## About CI on pull requests

Because this is a public repository, CI workflows on pull requests from forks do not start
automatically. A maintainer has to approve the run first, and changes to workflow files, project files
(`*.csproj`, `Directory.Build.*`) and `tools/` are reviewed with extra care since they execute during
the build. A short delay before checks appear is expected.

## Reporting security issues

Please do not use public issues for security problems. See [SECURITY.md](SECURITY.md).
