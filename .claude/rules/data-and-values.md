---
paths:
  - "src/Phoney/*.cs"
  - "src/Phoney/Data/**"
  - "src/Phoney/Modules/**"
  - "src/Phoney/Random/**"
  - "src/Phoney/Templates/**"
  - "src/Phoney/NationalIds/**"
  - "src/Phoney/Resources/**"
  - "data/**"
  - "tools/**"
  - "benchmarks/**"
---

# Locale data, modules and randomness

**Data pipeline.** faker.js locales → `data/raw/*.json` (Node, `tools/extract`) → `tools/Phoney.DataCompiler` → Brotli resources `src/Phoney/Resources/Locales/*.bin.br` (embedded) + generated integer key catalog `src/Phoney/Data/Generated/DataKeys.g.cs`. The compiler validates every `{{…}}` template against each locale's fallback chain. At runtime `LocaleStore` loads a locale lazily and flattens its fallback chain (`locale → … → en → base`) into one array, so a lookup is an array index. Modules read data by `DataKeys.*` integer keys, not strings. **Start-up is part of the design:** `LocaleResource.Open` decompresses a file and makes one pass that only records where each string and entry starts; `LocaleData.Get` decodes an entry (and the strings it uses) the first time its key is read, and the merge asks `LocaleResource.Has`, so a process that uses a few dozen keys never builds the rest. The first call of a process is dominated by JIT, so avoid on that path: big static initialisers (use one string parsed lazily, like `CharMappings`, or per-module registration, like `TemplateFunctions`), `Regex` (hand-written loops, see `InternetModule.RemoveInvalidEmailChars`), `FrozenDictionary` construction, and `ConcurrentDictionary.Count/Keys/Values` (they take all locks and initialise an EventSource; `KeyRegistry` keeps its own counters). `benchmarks/Phoney.Benchmarks.Comparison` has `cold`, `cold-phases` (time and JIT per step of the first call) and, published with `-p:AotComparison=true`, the same `cold` for Native AOT; measure with them before and after touching this path.

**Values.** `Faker` (per-locale, owns a `SeededRandom`, a seeded xoshiro256**) exposes lazily created modules (`src/Phoney/Modules`, one per faker.js module plus `NationalIdModule`). `Fake` is the thread-safe static facade over a per-thread `Faker`. `ReferenceDate` resolves as: explicit value > `TimeProvider` > `DefaultSeededReferenceDate` when seeded > system clock, so seeded dates don't drift. `IFaker` mirrors every public member of `Faker` (a test enforces it): add new modules/methods to both. Anything that draws randomness must draw from the faker's `SeededRandom`, and **the order of draws is part of the contract**: existing seeded output must not change, so new randomness goes after existing draws (see `PersonModule.Profile`).

**Country names.** An object's country and country code must name the same country. faker.js has no mapping, so `src/Phoney/Data/CountryNames.cs` pairs its 249 English names with ISO 3166-1 alpha-2 codes (checked against pycountry), and `CountryNames.German`/`.Swedish` name them for `de` and `sv`; `Identity` uses `CountryNames.For(language)`, else English. Each table is one string parsed on first use (like `CharMappings`), so it costs nothing on the first call of a process.

**Normal distribution.** `SeededRandom.Normal` is Box–Muller with exactly two draws and no cached state (item *n* stays stable under reseeding), and its logarithm and cosine are `PureMath` (series using `+ - * /` only): `Math.Log`/`Math.Cos` call the platform's libm, which may round the last bit differently, and seeded data must be identical on every OS (a test pins exact bits that were also reproduced in Python). Do not use `Math.Pow`/`Exp`/`Log`/`Sin`/`Cos` for generated values; `NumberModule` rounds with a table of powers of ten for the same reason. Likewise a `double`/`float` never becomes a `decimal` by a cast, `Convert.ToDecimal` or `CreateSaturating`: .NET 11 rounds those exactly (earlier releases to 15/7 significant digits, no switch back), so seeded decimals would differ between targets; `PortableDecimal` (`FromDouble`, `FromSingle`, `FromNumber`, `Create<T>`) is the .NET 10 conversion ported to plain arithmetic, compared bit for bit with the cast on .NET 10 (`PortableDecimalTests`). Likewise `string.Normalize` returns non-ASCII text unchanged without ICU (`InvariantGlobalization`), so diacritics are stripped through `Modules/Decomposition.FormKD` (ICU when present, else a table generated with ICU and cross-checked with Python); CI runs the tests once more with `DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=true` (and `DOTNET_SYSTEM_GLOBALIZATION_PREDEFINED_CULTURES_ONLY=false`, so tests can still create named `CultureInfo`s). `Number.Normal` (truncation by drawing again, then clamping after 100 misses) and `Normal<TNumber>` (rounding, type limits through `CreateSaturating`) build on it, and `ObjectGenerator<T>.WithNormalDistribution` is `With(member, faker => faker.Number.Normal<T>(…))` with the arguments validated when the rule is added, so reflection and generated models agree; it is in `RuleCatalog.MemberRules`.

**National ids.** `NationalIdScheme` pairs a generator with a validator per country and kind; `NationalIds` is the registry (schemes in `src/Phoney/NationalIds`). Every scheme must have a validator so tests can assert generated values.

**Templates.** `Template`/`TemplateFunctions` evaluate `{{module.method(args)}}` (case-insensitive, faker.js names plus .NET names); register new module methods in `TemplateFunctions.Modules.cs`.
