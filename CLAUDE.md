# CLAUDE.md

Phoney is a .NET fake-data library built on the locale data of faker.js. It targets every .NET LTS release Microsoft supports plus every stable release after it (now net10.0 and net11.0), and ships as `Phoney` (with its source generator, analyzers and code fixes packed inside) plus add-ons for TUnit, xUnit.net, NUnit, MSTest, DI, EF Core, NodaTime and WireMock.Net. The domain language (Faker, Module, Generator, Rule, Path, Feed, Convention, …) is defined in `CONTEXT.md`; use those words in code, tests and docs.

## Guidelines

Follow SOLID and DRY, work test first, and weigh performance, ease of use and robustness. Features support source generation and Native AOT wherever they can.

- **TDD:** write the failing test first, make it pass, then refactor. Run the one test (see Commands) before the whole suite.
- **Two models, one result:** every feature that touches object generation works through the reflection model and the source-generated one, with identical data for a seed, and adds no trim/AOT warnings. Reflection-only entry points carry `RequiresUnreferencedCode`/`RequiresDynamicCode`; `Fake.ForGenerated<T>()` is the unannotated facade entry for types with a generated model. The reflection model builds collections through the same typed `FakeScope` helpers as generated models (`ReflectionCollections`), never per-element reflection.
- **Performance:** lookups are array-indexed, hot paths are allocation-free, templates are parsed once. Check `benchmarks/` when touching them.
- **Ease of use:** one obvious call for the common case (`Fake.Populate(x)`, `faker.NationalId.Person()`), sensible defaults, and an exception message that says how to fix the problem.
- **Robustness:** validate arguments, fail loudly, and make results reproducible for a seed.

## Commands

```bash
dotnet build -c Release                  # warnings are errors (Directory.Build.props); public members need XML docs
dotnet test                              # all test projects; runner is Microsoft.Testing.Platform (global.json), tests use TUnit + Shouldly
dotnet test --project tests/Phoney.Tests -- --treenode-filter "/*/*/PopulateTests/Keeps_what_is_set_and_fills_the_rest"   # one test
dotnet test --project tests/Phoney.Tests -- --treenode-filter "/*/*/NationalIdTests/*"                                      # one class
dotnet test --project tests/Phoney.NodaTime.Tests                                                                            # one add-on (also .DependencyInjection/.EntityFrameworkCore/.MSTest/.NUnit/.SourceGenerator/.TUnit/.WireMock/.Xunit)
dotnet test --project tests/Phoney.Xunit.Tests -p:TestAgainstFloors=true                                                     # an add-on against its dependency floor
dotnet publish tests/Phoney.AotSmoke -c Release -p:TreatWarningsAsErrors=true && artifacts/aot/Phoney.AotSmoke   # Native AOT: trim/AOT warnings must stay at zero
dotnet run -c Release --project benchmarks/Phoney.Benchmarks -- --filter '*'
dotnet restore                           # after changing a PackageVersion: commit the packages.lock.json files it updates (CI restores in locked mode)
```

- The supported .NET versions are named once, `PhoneyTargetFrameworks` in `Directory.Build.props`; projects use it (or `PhoneyTestTargetFrameworks`/`PhoneyAppTargetFramework`) and never name a version themselves, and `TargetFrameworkTests` checks that global.json, the workflows and the README follow it. `.github/workflows/dotnet-support.yml` runs `tools/Phoney.DotNetSupport` weekly and fails when Microsoft's release index says a release should be added or dropped. Tests target only the newest locally; CI (`GITHUB_ACTIONS=true`) tests every target, runs the AOT publish and executes the binary.
- On a Mac the AOT link step can fail with `library 'ssl' not found` (then `brotlienc`) because Homebrew's libs are not on the linker path; prefix the publish with `LIBRARY_PATH=/opt/homebrew/opt/openssl@3/lib:/opt/homebrew/opt/brotli/lib` (needs `brew install openssl@3 brotli`). The compile step before the link is what reports AOT warnings.
- Locale data is refreshed with `cd tools/extract && npm install --save-exact @faker-js/faker@latest && node export-locales.mjs ../../data/raw`, then `dotnet run --project tools/Phoney.DataCompiler`, then `dotnet test`. CI fails if `data/`, `src/Phoney/Resources`, `src/Phoney/Data/Generated` or the README locale table differ from a fresh import, so those are only ever written by the import.

## The seed contract

Seeded output is a public promise: the same seed gives the same data on every OS, every target framework and both models, release after release. Everything below protects it, and the rule files give the detail for each area.

- **Draw order is part of the contract.** Anything random draws from the faker's `SeededRandom`, and new randomness goes after existing draws (see `PersonModule.Profile`), so existing seeded output never moves. A new member kind that fills existing objects is appended after all other members for the same reason.
- **Portable arithmetic.** Generated values use `PureMath` instead of `Math.Pow`/`Exp`/`Log`/`Sin`/`Cos` (libm rounds differently per OS), `PortableDecimal` instead of a `double`/`float` → `decimal` cast (.NET 11 rounds those differently from .NET 10), and `Modules/Decomposition.FormKD` instead of `string.Normalize` (invariant globalization skips it).
- **Machine-independent inputs.** Generation paths use the faker's `ReferenceDate` and sorted iteration, and never generate types whose values depend on the machine (`CultureInfo`, `TimeZoneInfo`).
- **One hook per concern, shared by both models.** Rules, conventions and constraints are applied in `FakeScope.Get`; nested objects, subtypes and type generators go through `FakeScope.NestedObject`; which source decides a member is `MemberPlan.Build`; what a type is made as is `ValueShapes.Of`. Put new behaviour in those places and both models follow without model changes.
- **Numbered enums are append-only.** Generated code embeds the numeric values of `ConventionKind` and `TypeCategory`, so new values go at the end.
- **Files compiled into both the runtime and the netstandard2.0 generator** (`src/Phoney/Generation/Shared/*.cs`: `ConventionRules`, `MemberShapes`, `ConstraintState`, `ValueShapes`, `StrictCoverage`, `LifecycleGraph`) stay free of APIs newer than netstandard2.0.
- **`IFaker` mirrors every public member of `Faker`** (a test enforces it), and `RuleCatalog.MemberRules` lists every member rule of `ObjectGenerator<T>` (`RuleCatalogTests`): add to both sides.

## Where the detail lives

Subsystem notes are path-scoped rules in `.claude/rules/`. They load when you read or edit a matching file; a change made only through the shell (`sed -i`, a script) doesn't load them, so read the file for the area first.

- `data-and-values.md`: the locale pipeline and lazy start-up, `Faker`/`Fake`, reference dates, the normal distribution, country names, national ids, templates.
- `object-generation.md`: `ObjectGenerator<T>`, `FakeScope`, identity and timelines, runs and fakers, the member plan, member views, changing the model contract.
- `member-types.md`: collections, read-only collections, subtypes, parameter defaults, data annotations, adapted scalars (NodaTime).
- `generator-rules.md`: weighted choices, subsets, feeds and export, paths, type generators, back-references, parent keys, conditions, object validation, uniqueness, forks and keys, invalid and boundary data.
- `lifecycles.md`: lifecycles, stamps, histories and their analyzers.
- `checks-and-seeds.md`: property checks and shrinking, parameter and stateful checks, `[FakeCheck]`/`[FakeSeed]` in each test framework.
- `analyzers.md`: PHONEY004–014, analyzer parity with the runtime, code fixes.
- `packages.md`: the packages, the add-ons and their dependency floors, ReadyToRun packing, Renovate, and the build and release settings (lock files, public API files, MinVer, package validation).

When one of those notes no longer matches the code, fix the note in the same change.

## Conventions

- Tests use TUnit (`[Test]`, `[Arguments]`) with Shouldly. Verify new checksum or format logic against an independent implementation (the national id schemes were cross-checked with `python-stdnum`), not only against itself.
- Time budgets in tests are processor time of the test's thread (`CpuTime.Of`), and "linear, not quadratic" is the ratio of two sizes measured side by side (`Growth.Factor`). CI runners are shared (macOS has three cores for every test process) and a busy one stretches a 1 s parse to 20 s, so tests never assert wall-clock time.
- The build enforces reproducibility for `src/**`: `src/BannedSymbols.txt` (BannedApiAnalyzers, RS0030) bans `System.Random`, `DateTime`/`DateTimeOffset` clocks, `Guid.NewGuid`, `Environment.TickCount` and `Convert.ToDecimal(double/float)`. A deliberate use (the system-clock fallback, the random base seed of an unseeded generator) needs `#pragma warning disable RS0030 // reason`. `.editorconfig` makes the performance rules (CA18xx…) and the culture rules (CA1304/1305/1309–1311) warnings for `src/**`, so new code passes them or justifies a suppression.
- `tools/Phoney.DevAnalyzers` (not shipped, referenced by `src/Directory.Build.props`): PHONEYDEV001 reports `foreach`, spreads and order-sensitive LINQ over `HashSet`, `Dictionary`, the concurrent/immutable/frozen dictionaries and sets and their `Keys`/`Values`; sort first (`Order`/`OrderBy` with an ordinal comparer), keep an ordered list next to the set, or `#pragma warning disable PHONEYDEV001 // why the order can't matter`. It doesn't see interfaces (`IDictionary`, `ISet`), so review those by hand. PHONEYDEV002 reports `double`/`float` → `decimal` conversions (casts, and `CreateSaturating`/`CreateChecked`/`CreateTruncating` into `decimal` or a type parameter that may be one); use `PortableDecimal`.
- `Phoney`, `Phoney.DependencyInjection` and `Phoney.NodaTime` are `IsAotCompatible`. `Phoney.EntityFrameworkCore` and `Phoney.TUnit` use reflection by design (`HasFakeData`, `[FakeData]`), so they only enable the trim/AOT analyzers and annotate or justify each reflection use; describe them as reflection-based, not AOT compatible.
- The C# examples in `docs/` (seeds, cookbook, coming from Bogus, FAQ), the README and the package READMEs are regions of tests in `tests/<project>/Docs/*Examples.cs` (`// snippet: name` … `// end snippet`; core examples in `Phoney.Tests`, an add-on's or test framework's in its own test project, the shared shop model in `tests/Shared/DocShop.cs`), written into the markdown with `PHONEY_UPDATE_DOCS=1` and checked by `DocExampleTests` (in `Phoney.Tests`, it reads every test project). Change the test, then regenerate the code block. `ReadmeExamples` runs the README's core examples; `ReadmeCompiledExamples` only compiles those that change app-wide state, read files or call application code. Not compiled: the main README's four-framework `[FakeData]` overview and the Bogus side of the migration guide.
- The root files are pinned by `RootFilesTests` (`tests/Phoney.Tests/Repository`): `.gitignore` is `dotnet new gitignore` with Phoney's own entries appended at the end (regenerate the template part rather than editing it), `.gitattributes` normalises line endings and marks every tracked binary extension `binary`, `nuget.config` has nuget.org as its only source with a `*` package source mapping (a new feed needs its own mapping), `global.json` rolls forward with `latestFeature`, `LICENSE` is the unmodified MIT text, and the packed READMEs link files with absolute `https://github.com/Quattordici/Phoney/blob/main/…` URLs, because nuget.org renders them without the repository.
- The README documents every feature for users (add-on packages also in their own `src/<Package>/README.md`) and holds the generated locale table between `<!-- locales:start/end -->` markers. Keep `samples/Phoney.Samples` showing the core features.
- New diagnostics go in `AnalyzerReleases.Unshipped.md` and the README diagnostics table.

## Agent skills

- **Issue tracker:** GitHub Issues for `Quattordici/Phoney`, via the `gh` CLI. See `docs/agents/issue-tracker.md`.
- **Triage labels:** `needs-triage`, `needs-info`, `ready-for-agent`, `ready-for-human`, `wontfix`. See `docs/agents/triage-labels.md`.
- **Domain docs:** single context, one `CONTEXT.md` and `docs/adr/` at the repo root. See `docs/agents/domain.md`.
