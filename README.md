<!-- An absolute URL so the logo also shows on nuget.org, which renders this README but not relative images. -->
# [![Phoney](https://raw.githubusercontent.com/Quattordici/Phoney/main/images/phoney-logo.png)](https://github.com/Quattordici/Phoney)

[![NuGet](https://img.shields.io/nuget/v/Phoney.svg?label=NuGet)](https://www.nuget.org/packages/Phoney)
[![NuGet downloads](https://img.shields.io/nuget/dt/Phoney.svg?label=Downloads)](https://www.nuget.org/packages/Phoney)

[![Quality Gate](https://sonarcloud.io/api/project_badges/measure?project=Quattordici_Phoney&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=Quattordici_Phoney)
[![Reliability](https://sonarcloud.io/api/project_badges/measure?project=Quattordici_Phoney&metric=reliability_rating)](https://sonarcloud.io/summary/new_code?id=Quattordici_Phoney)
[![Security](https://sonarcloud.io/api/project_badges/measure?project=Quattordici_Phoney&metric=security_rating)](https://sonarcloud.io/summary/new_code?id=Quattordici_Phoney)
[![Maintainability](https://sonarcloud.io/api/project_badges/measure?project=Quattordici_Phoney&metric=sqale_rating)](https://sonarcloud.io/summary/new_code?id=Quattordici_Phoney)
[![Snyk](https://snyk.io/test/github/Quattordici/Phoney/badge.svg)](https://github.com/Quattordici/Phoney/actions/workflows/ci.yml?query=branch%3Amain)

**Fast, easy and flexible fake data for .NET**, powered by the locale data of [faker.js](https://github.com/faker-js/faker).

- **76 locales** imported from faker.js (`@faker-js/faker` 10.6.0), kept up to date by an automated sync pipeline.
- **One line to a value or a fully populated object**: `Fake.Person.FullName()`, `Fake.Many<Customer>(100)`. Name conventions fill `FirstName`, `Email`, `BillingCity`, `Price`, `CreatedAt`… and the names, email and avatar of one object belong to the same person.
- **Flexible**: fluent, immutable generators, rules that depend on other members or reach into nested ones (`.With(x => x.Lines.Each().Sku, …)`), uniqueness, conditions, numbering, weighted choices, subtypes and `[JsonDerivedType]`, strict mode checked at compile time, custom conventions and locales, faker.js-style templates.
- **Property checks that shrink**: `Fake.For<Order>().Check(o => Pricing.Total(o) >= 0)` tests a property on a hundred realistic orders and, when one fails, shrinks it to the simplest order your own rules can make that still fails, with the seed to replay it. `Fake.Check((Order o, int discount) => …)` and `[FakeCheck]` (xUnit, NUnit, MSTest and TUnit) do the same for parameters. `Fake.Steps(() => new Account())` runs random sequences of steps against a state and shrinks a failing sequence to the shortest one that still breaks an invariant.
- **Test-focused**: invalid and boundary data from your data annotations, `[FakeData]` for xUnit, NUnit, MSTest and TUnit, replayable random tests (`PHONEY_SEED=… dotnet test`), a `TimeProvider` for "now", and stable stand-ins for real data (`Fake.Keyed("customer:42")`, `Pseudonymize`).
- **Data from files and to files**: fill members from the rows of a CSV or JSON file, or write generated objects as CSV or JSON.
- **Fast**: array-indexed, allocation-free lookups, templates parsed once, and a **source generator** that makes generation reflection free, trim and Native AOT safe ([benchmarks](#performance)).
- **Deterministic**: the same seed gives the same data, dates included, on every OS, CPU and .NET version, with or without ICU, and every day you run it; item *n* is the same whether you generate 1 or 1,000,000 items, sequentially or in parallel.

| Package | What it adds | |
|---|---|---|
| `Phoney` | fakers, generators, the source generator and the analyzers | [![NuGet](https://img.shields.io/nuget/v/Phoney.svg?label=)](https://www.nuget.org/packages/Phoney) |
| `Phoney.MSTest` | [`[FakeData]`, `[FakeSeed]` and `[FakeCheck]` for MSTest](#test-data-in-xunit-nunit-mstest-and-tunit) | [![NuGet](https://img.shields.io/nuget/v/Phoney.MSTest.svg?label=)](https://www.nuget.org/packages/Phoney.MSTest) |
| `Phoney.NUnit` | [`[FakeData]`, `[FakeSeed]` and `[FakeCheck]` for NUnit](#test-data-in-xunit-nunit-mstest-and-tunit) | [![NuGet](https://img.shields.io/nuget/v/Phoney.NUnit.svg?label=)](https://www.nuget.org/packages/Phoney.NUnit) |
| `Phoney.TUnit` | [`[FakeData]`, `[FakeSeed]` and `[FakeCheck]` for TUnit](#test-data-in-xunit-nunit-mstest-and-tunit) | [![NuGet](https://img.shields.io/nuget/v/Phoney.TUnit.svg?label=)](https://www.nuget.org/packages/Phoney.TUnit) |
| `Phoney.Xunit` | [`[FakeData]`, `[FakeSeed]` and `[FakeCheck]` for xUnit.net v3](#test-data-in-xunit-nunit-mstest-and-tunit) | [![NuGet](https://img.shields.io/nuget/v/Phoney.Xunit.svg?label=)](https://www.nuget.org/packages/Phoney.Xunit) |
| `Phoney.DependencyInjection` | [`services.AddPhoney()`, `IFaker`, injectable generators](#dependency-injection-and-aspnet-core) | [![NuGet](https://img.shields.io/nuget/v/Phoney.DependencyInjection.svg?label=)](https://www.nuget.org/packages/Phoney.DependencyInjection) |
| `Phoney.EntityFrameworkCore` | [`HasFakeData` seed data](#ef-core-seeding) | [![NuGet](https://img.shields.io/nuget/v/Phoney.EntityFrameworkCore.svg?label=)](https://www.nuget.org/packages/Phoney.EntityFrameworkCore) |
| `Phoney.NodaTime` | [NodaTime values and members](#nodatime) | [![NuGet](https://img.shields.io/nuget/v/Phoney.NodaTime.svg?label=)](https://www.nuget.org/packages/Phoney.NodaTime) |
| `Phoney.WireMock` | [Fake JSON bodies for WireMock.Net mocks](#wiremocknet-mocks) | [![NuGet](https://img.shields.io/nuget/v/Phoney.WireMock.svg?label=)](https://www.nuget.org/packages/Phoney.WireMock) |

Targets .NET 10 and .NET 11: every .NET LTS release Microsoft supports, and every stable release after it.

```bash
dotnet add package Phoney
```

## Quick start

Everything starts from the `Phoney` namespace (`using Phoney;`):

<!-- snippet: readme-quick-start -->
```csharp
// Values
Fake.Person.FullName();                         // "Madisen Collins"
Fake.Internet.Email();                          // "Ryann_Beahan@yahoo.com"
Fake.Location.StreetAddress(useFullAddress: true);

// A whole, coherent person: names, email, username, phone, birthdate and age, address, national id
PersonProfile p = Fake.Person.Profile();

// A specific locale and a seed
var faker = new Faker("sv", seed: 42);
faker.Person.FullName();                        // "Madeleine Öberg Nordström"
faker.Finance.Iban("SE", formatted: true);      // valid check digits

// Objects
Customer customer = Fake.One<Customer>();
List<Customer> customers = Fake.Many<Customer>(1_000);
List<Customer> someCustomers = Fake.Many<Customer>(3, 10);   // a count from 3 to 10, chosen from the seed
```
<!-- end snippet -->

### Where next

| | |
|---|---|
| **[Choosing a seed](https://github.com/Quattordici/Phoney/blob/main/docs/seeds.md)** | fixed, replayable or keyed data, and which call gives which |
| **[Cookbook](https://github.com/Quattordici/Phoney/blob/main/docs/cookbook.md)** | database-ready aggregates, validator tests, masked production data, fixture files |
| **[Coming from Bogus](https://github.com/Quattordici/Phoney/blob/main/docs/coming-from-bogus.md)** | `RuleFor`, `RuleSet`, `UseSeed`… and their Phoney counterparts |
| **[Questions and answers](https://github.com/Quattordici/Phoney/blob/main/docs/faq.md)** | a `null` member, a value that moved, an unexpected warning |

Every example in the guides is a test that runs in CI. The rest of this page is the reference: [values](#values), [national ids](#national-and-tax-ids), [locales](#locales), [templates](#templates), [objects](#objects), [the source generator](#source-generator-and-native-aot), [property checks](#property-checks), [test frameworks](#test-data-in-xunit-nunit-mstest-and-tunit), [DI](#dependency-injection-and-aspnet-core), [EF Core](#ef-core-seeding), [NodaTime](#nodatime), [WireMock.Net](#wiremocknet-mocks) and [performance](#performance).

## Values

A `Faker` groups values by topic:

| Module | Examples |
|---|---|
| `Person` | `Profile()`, `FirstName(Sex.Female)`, `LastName()`, `FullName()`, `Sex()`, `JobTitle()`, `Bio()`, `Prefix()` |
| `Location` | `Address()`, `StreetAddress()`, `City()`, `ZipCode()`, `State()`, `Country()`, `CountryCode()`, `Latitude()`, `NearbyGpsCoordinate()` |
| `Internet` | `Email()`, `Username()`, `Url()`, `DomainName()`, `Ipv4(IPv4Network.PrivateC)`, `Ipv6()`, `Mac()`, `Password()`, `UserAgent()`, `Jwt()`, `Emoji()`, `Color()` |
| `Phone` | `Number(PhoneStyle.International)`, `Imei()` |
| `Company` / `Commerce` | `Name()`, `CatchPhrase()`, `ProductName()`, `Price()`, `Isbn()`, `Upc()`, `Ean13("40")`, `Ean8()` |
| `Finance` | `Iban()`, `Bic()`, `CreditCardNumber(CardIssuer.Visa)`, `Currency()`, `Amount()`, `RoutingNumber()`, `BitcoinAddress()` |
| `NationalId` | `Person()`, `Company()`, `Vat()`: a Swedish personnummer, a US SSN, a Brazilian CPF… with valid check digits ([more](#national-and-tax-ids)) |
| `Date` | `Past()`, `Future()`, `Recent()`, `Soon()`, `Between(...)`, `Birthdate(18, 65)`, `Month()`, `Weekday()` |
| `Lorem` / `Word` | `Sentence()`, `Paragraphs()`, `Slug()`, `Noun(minLength: 5)` |
| `String` / `Number` | `Uuid()`, `UuidV7()`, `Ulid()`, `NanoId()`, `AlphaNumeric(10)`, `Int(1, 6)`, `Decimal(0, 100, 2)`, `Normal(175, 8)`, and one call per numeric type (`Byte()`, `UShort()`, `Int128()`, `Half()`, `BigInteger(min, max)`…) |
| `Color` | `Human()`, `Hex()`, `Rgb()` (typed, with `ToCss()`/`ToHex()`), `Hsl()`, `Lab()` |
| `Image` | `Url(640, 480)`, `Avatar(Sex.Female)`, `AvatarGitHub()`, `DataUri()` (self-contained SVG) |
| `Helpers` | `FromRegExp("[A-Z]{3}-\\d{4}")`, `Slugify()`, `LuhnCheck()`, `Multiple(() => …, 5)`, `UniqueValues(() => …, 10)` |
| `Git` | `Branch()`, `CommitMessage()`, `CommitSha()`, `CommitDate()`, `CommitEntry()` (a commit as `git log` prints it) |
| `Airline` | `Airline()`, `Airport()`, `Airplane()`, `FlightNumber()`, `RecordLocator()`, `Seat()` |
| also | `Animal`, `Book`, `Music`, `Food`, `Hacker`, `Vehicle` (with valid VINs), `Science`, `Database`, `System` |

- **Checksums are real**: credit cards and IMEIs pass Luhn, IBANs pass MOD 97, and ISBN, UPC, VIN and ABA routing numbers have valid check digits.
- **`Person.Profile()`** returns a `PersonProfile` whose parts belong together: the names match the sex, email and username come from the names, the age matches the birthdate, and the national id encodes birthdate and sex. `faker.Person.Profile(Sex.Female, minAge: 25, maxAge: 40)` narrows it, and `Location.Address()` gives just an address, as parts.
- **`faker.Random`** is the seeded source of randomness (xoshiro256\*\*) for your own values: `Int`, `Long`, `Double`, `Decimal`, `Bool(0.2)`, `Element(items)`, `Elements(list, 3)`, `Shuffled(items)`, `Weighted(("gold", 1), ("silver", 3))`, `Enum<T>()`, `Guid()`, `ReplaceSymbols("##??")`.
- **Arguments are checked**: a negative length or count, a `NaN` or infinite bound or a negative age throws an argument exception that names the parameter (zero asks for none: `String.Alpha(0)` is `""`). Ranges reach the ends of their types (`Number.Double(double.MinValue, double.MaxValue)`), and relative dates stop at the ends of the calendar.
- **Image URLs** come from replaceable templates, so data doesn't have to point at public placeholder services: `ImageSources.UseHost("https://images.test")`, or `ImageSources.Photo = "https://cdn.example.com/{width}x{height}?s={seed}"`.
- `Fake.*` is a thread-safe static facade over a per-thread `Faker`; a `Faker` itself is not thread-safe.

### Reproducible data

A seed fixes values *and* dates: seeded fakers and generators compute relative dates (past, recent, birthdates, ages) from `Faker.DefaultSeededReferenceDate` (2025-01-01 UTC) unless you set `ReferenceDate`, so seeded output doesn't change from one day to the next.

<!-- snippet: readme-reproducible -->
```csharp
var faker = new Faker("de", seed: 2024);                         // same values and dates on every run
var later = new Faker("de", seed: 2024) { ReferenceDate = DateTimeOffset.UtcNow }; // opt back into "now"

using var _ = Fake.Seeded(42);           // Fake.*, Fake.One/Many/For are reproducible in this scope only, even with tests in parallel
Fake.Seed(42);                           // or seed the facade app-wide (every thread starts the same sequence)

Parallel.For(0, 1_000, i =>
{
    using var fork = Fake.Fork(i);       // a faker of item i's own, from the seed and the index: the same whatever the thread timing
    Save(Fake.Person.FullName(), Fake.One<Order>());
});
```
<!-- end snippet -->

`ObjectGenerator<T>.Seed(n)` does the same for a generator, and `GenerateParallel` forks for you. A `Fake.Seeded` scope flows into the tasks and workers started inside it, so they would share one faker without `Fake.Fork(i)` (or `faker.Fork(i)`). One exception: `Unique(...)` members combined with `GenerateParallel` depend on thread timing. Scopes nest; one disposed out of order never brings back a scope that has ended, and a task that outlives its scope goes back to the enclosing one. For tests that run on random data but can be replayed, see [`[FakeSeed]` and `FakeSeed.Run`](#replayable-random-data).

### Controlling "now" with `TimeProvider`

Relative dates can follow a .NET `TimeProvider`, such as `FakeTimeProvider` from `Microsoft.Extensions.TimeProvider.Testing`, so they move with the clock your tests already control:

<!-- snippet: readme-time-provider -->
```csharp
var time = new FakeTimeProvider(new DateTimeOffset(2030, 1, 1, 0, 0, 0, TimeSpan.Zero));

var faker = new Faker("sv") { TimeProvider = time };            // faker.Date.Past() is before 2030-01-01
var orders = Fake.For<Order>().TimeProvider(time).Generate(10);   // CreatedAt, ages, timelines follow the clock
var rows = Fake.Arguments(method).TimeProvider(time).Generate(5); // argument rows too
Fake.TimeProvider = time;                                         // the static facade, Fake.For/One/Many and Fake.Arguments
time.Advance(TimeSpan.FromDays(30));                              // read on every use, so dates move along
```
<!-- end snippet -->

The reference date is, in order: an explicit `ReferenceDate`, the `TimeProvider`, `DefaultSeededReferenceDate` for seeded fakers and generators, and otherwise the system clock.

## National and tax IDs

Personal identity numbers, company registration numbers and VAT numbers come with **valid check digits** and use the locale's country unless you pass one:

<!-- snippet: readme-national-ids -->
```csharp
var faker = new Faker("sv", seed: 1);
faker.NationalId.Person();                                   // "19761015-5736" (personnummer)
faker.NationalId.Person("NO", birthDate: new DateOnly(1990, 5, 17), sex: Sex.Female, formatted: false);
faker.NationalId.Company();                                  // "538599-9650" (organisationsnummer)
faker.NationalId.Vat("GB");                                  // "GB 904 0044 78"

NationalIds.IsValid(NationalIdKind.Person, "SE", "19761015-5736");   // true: every scheme also validates
NationalIds.Supported(NationalIdKind.Vat);                           // ["DK", "FI", "FR", "GB", "NO", "PL", "SE"]
NationalIds.Register(new MyEmployeeNumbers());                       // your own, derived from NationalIdScheme
```
<!-- end snippet -->

| | Person | Company | VAT |
|---|---|---|---|
| SE | personnummer | organisationsnummer | ✓ |
| NO | fødselsnummer | organisasjonsnummer | ✓ |
| DK | CPR | CVR | ✓ |
| FI | henkilötunnus | Y-tunnus | ✓ |
| US | SSN (format rules, no check digit) | EIN | |
| GB | NINO (format rules, no check digit) | | ✓ |
| BR | CPF | CNPJ | |
| PL | PESEL | REGON | ✓ (NIP) |
| NL | BSN | | |
| ES | DNI | | |
| FR | NIR | SIREN | ✓ |
| CA | SIN | | |

- Where the number encodes a birth date and sex (SE, NO, DK, FI, PL, FR) it encodes the ones you pass, so a `PersonProfile` or a generated object has an id that agrees with its `BirthDate` and `Sex`.
- Members named `Personnummer`, `Ssn`, `NationalId`, `Cpf`, `Pesel`… (person), `OrgNr`, `Cnpj`, `Ein`… (company) and `VatNumber` get these values by convention. A locale whose country has no scheme leaves them empty, and `NationalId` throws a `PhoneyDataUnavailableException`, so pass the country there.
- The numbers are structurally valid, not issued: they can coincide with real numbers, so use them for test data only. Danish CPR numbers satisfy the classic mod-11 rule, so old and new validators accept them.

## Locales

<!-- snippet: readme-locales -->
```csharp
var all = Locales.All;                    // 76 locales plus `base`, with code, title, endonym, script, fallback chain
var austrian = new Faker("de-AT");        // de_AT → de → en → base
var current = new Faker(CultureInfo.CurrentCulture); // "sv-SE" → sv, "sr-Latn-RS" → sr_RS_latin
Fake.Locale = "fr";                       // default for Fake.* and generators
```
<!-- end snippet -->

<details>
<summary>Supported locales</summary>

<!-- locales:start -->
76 locales from faker.js 10.6.0. Codes accept `-` or `_` and any casing (`de-AT`, `de_at`). .NET culture names resolve to the closest locale, including script-tagged ones (`sv-SE` → `sv`, `sr-Latn-RS` → `sr_RS_latin`, `zh-Hant-TW` → `zh_TW`, `ckb-IQ` → `ku_ckb`, `no` → `nb_NO`); a requested script is never substituted.

| Code | Language | Native name | Falls back to |
|---|---|---|---|
| `af_ZA` | Afrikaans (South Africa) | Afrikaans (Suid-Afrika) | en |
| `ar` | Arabic | اَلْعَرَبِيَّةُ | en |
| `az` | Azerbaijani | azərbaycan dili | en |
| `bn_BD` | Bengali (Bangladesh) | বাংলা (বাংলাদেশ) | en |
| `cs_CZ` | Czech (Czechia) | čeština (Česká republika) | en |
| `cy` | Welsh | Cymraeg | en |
| `da` | Danish | Dansk | en |
| `de` | German | Deutsch | en |
| `de_AT` | German (Austria) | Deutsch (Österreich) | de → en |
| `de_CH` | German (Switzerland) | Deutsch (Schweiz) | de → en |
| `dv` | Maldivian | ދިވެހި | en |
| `el` | Greek | Ελληνικά | en |
| `en` | English | English | — |
| `en_AU` | English (Australia) | English (Australia) | en |
| `en_AU_ocker` | English (Australia Ocker) | English (Australia) | en_AU → en |
| `en_BORK` | English (Bork) | English (Bork) | en |
| `en_CA` | English (Canada) | English (Canada) | en |
| `en_GB` | English (Great Britain) | English (Great Britain) | en |
| `en_GH` | English (Ghana) | English (Ghana) | en |
| `en_HK` | English (Hong Kong) | English (Hong Kong) | en |
| `en_IE` | English (Ireland) | English (Ireland) | en |
| `en_IN` | English (India) | English (India) | en |
| `en_NG` | English (Nigeria) | English (Nigeria) | en |
| `en_NP` | English (Nepal) | English (Nepal) | en |
| `en_US` | English (United States) | English (United States) | en |
| `en_ZA` | English (South Africa) | English (South Africa) | en |
| `eo` | Esperanto | Esperanto | en |
| `es` | Spanish | Español | en |
| `es_MX` | Spanish (Mexico) | Español (México) | es → en |
| `fa` | Farsi/Persian | فارسی | en |
| `fi` | Finnish | suomi | en |
| `fr` | French | Français | en |
| `fr_BE` | French (Belgium) | Français (Belgique) | fr → en |
| `fr_CA` | French (Canada) | Français (Canada) | fr → en |
| `fr_CH` | French (Switzerland) | Français (Suisse) | fr → en |
| `fr_LU` | French (Luxembourg) | Français (Luxembourg) | fr → en |
| `fr_SN` | French (Senegal) | Français (Sénégal) | fr → en |
| `he` | Hebrew | עברית | en |
| `hr` | Croatian | Hrvatski | en |
| `hu` | Hungarian | magyar | en |
| `hy` | Armenian | Հայերեն | en |
| `id_ID` | Indonesian (Indonesia) | Bahasa Indonesia (Indonesia) | en |
| `it` | Italian | Italiano | en |
| `ja` | Japanese | 日本語 | en |
| `ka_GE` | Georgian (Georgia) | ქართული (საქართველო) | en |
| `ko` | Korean | 한국어 | en |
| `ku_ckb` | Kurdish (Sorani) | کوردی (سۆرانی) | en |
| `ku_kmr_latin` | Kurdish (Kurmanji, Latin) | Kurdî (Kurmancî) | en |
| `lv` | Latvian | latviešu valoda | en |
| `mk` | Macedonian | македонски јазик | en |
| `mn_MN_cyrl` | Mongolian (Mongolia, Cyrillic) | Монгол (Монгол Улс, Кирилл) | en |
| `nb_NO` | Norwegian (Norway) | Norsk bokmål (Norge) | en |
| `ne` | Nepali | नेपाली | en |
| `nl` | Dutch | Nederlands | en |
| `nl_BE` | Dutch (Belgium) | Nederlands (België) | nl → en |
| `pl` | Polish | Polski | en |
| `pt_BR` | Portuguese (Brazil) | Português (Brasil) | en |
| `pt_PT` | Portuguese (Portugal) | Português (Portugal) | en |
| `ro` | Romanian | Română | en |
| `ro_MD` | Romanian (Moldova) | Română (Moldova) | ro → en |
| `ru` | Russian | Русский | en |
| `sk` | Slovak | slovenčina | en |
| `sl_SI` | Slovenian (Slovenia) | Slovensko (Slovenia) | en |
| `sr_RS_latin` | Serbian (Serbia, Latin) | srpski (Srbija, latinica) | en |
| `sv` | Swedish | Svenska | en |
| `ta_IN` | Tamil (India) | தமிழ் (இந்தியா) | en |
| `th` | Thai | ไทย | en |
| `tr` | Turkish | Türkçe | en |
| `uk` | Ukrainian | Українська | en |
| `ur` | Urdu | اردو | en |
| `uz_UZ_latin` | Uzbek (Uzbekistan, Latin) | O'zbekcha | en |
| `vi` | Vietnamese | Tiếng Việt | en |
| `yo_NG` | Yoruba (Nigeria) | Yoruba (Naijiria) | en |
| `zh_CN` | Chinese (China) | 中文 (中国) | en |
| `zh_TW` | Chinese (Taiwan) | 中文 (臺灣) | en |
| `zu_ZA` | Zulu (South Africa) | isiZulu (Iningizimu Afrika) | en |
<!-- locales:end -->

</details>

Fallback works like faker.js: each data group (`person.first_name`, `location.city_pattern`…) comes from the first locale in the chain that defines it, and data a locale marks as not applicable (name prefixes in Azerbaijani) is never borrowed from another locale.

### Custom data

<!-- snippet: readme-custom-data -->
```csharp
// A new locale on top of an existing one
Locales.Register("sv_dalarna", l => l
    .FallbackTo("sv")                                  // sv → en → base
    .Cities("Mora", "Falun", "Rättvik")
    .FirstNames(Sex.Female, "Kerstin", "Margit")      // male names still come from sv
    .EmailDomains("dalarna.example")
    .PhoneFormats("0250-## ## ##"));

// Extra or replaced data in an existing locale, by typed method or faker.js data path
Locales.Extend("en", l => l
    .CompanyNames("{{Person.LastName}} & Sons", "Acme {{Commerce.Department}}")
    .Set("commerce.department", "Toys", "Garden")
    .Set("person.nickname", "Ace", "Buddy"));          // new paths are allowed: faker.Pick("person.nickname")

Locales.Register("en_PIRATE", File.OpenRead("pirate.json"), "en");   // a faker.js locale file
```
<!-- end snippet -->

A built-in locale can't be registered again (that would drop its data for every locale that falls back to it), and a locale can't fall back to itself: both throw and say what to use instead.

Typed methods cover `FirstNames`, `LastNames`, `JobTitles`, `Cities`, `Streets`, `States`, `Countries`, `ZipCodeFormats`, `PhoneFormats`, `EmailDomains`, `CompanyNames` and `LoremWords`. Each replaces only that data; everything else is inherited.

## Templates

Templates use the same names as the API:

<!-- snippet: readme-templates -->
```csharp
faker.Parse("{{Person.FirstName}} ordered {{Commerce.ProductName}} from {{Company.Name}}");
faker.Parse("Ticket {{Helpers.FromRegExp([A-Z]{3}-[0-9]{4})}}, PIN {{String.Numeric(4)}}");
TemplateFunctions.Register("Shop.Sku", (f, _) => f.Random.ReplaceSymbols("SKU-#####"));   // your own functions
```
<!-- end snippet -->

- **faker.js templates work unchanged**: names are case-insensitive (`{{person.firstName}}`), and locale data paths and record fields (`{{airline.airport.iataCode}}`) work too.
- **Options** are an options object or the plain value: `{{number.int({"min":1,"max":9})}}`, `{{string.alpha({"length":8,"casing":"upper","exclude":["O","I"]})}}`, `{{person.firstName({"sex":"female"})}}`, `{{internet.mac("-")}}`. JavaScript literals, which need no escaping in a C# string, work as well: `{{number.int({min: 1, max: 9})}}`, `{{location.zipCode('#####')}}`. A wrong value (`"sex":"robot"`) throws a `FormatException` that says what is accepted, and so does a length above 100,000 characters, a count above its limit, an argument to a function that takes none (`{{airline.seat(5)}}`), an option the function doesn't use (faker.js' `multipleOf` on `{{number.float}}`, or a typo such as `maks`) and an option of the wrong type (`{memorable: 'yes'}`), so an option Phoney doesn't have is never silently ignored. Functions you register read their arguments as they like. Dates between two dates are `{{date.between({from: '2020-01-01', to: '2020-12-31'})}}`. Lengths and counts can be a range, as in faker.js: `{{lorem.words({min: 2, max: 5})}}`, `{{string.alpha({length: {min: 4, max: 8}})}}`, `{{word.noun({length: {min: 4, max: 6}})}}` (in code, `faker.Lorem.Words(2, 5)` and `faker.Lorem.Sentence(3, 6)`).
- **Only `{{` followed by a letter starts an expression.** `{{ person.firstName }}` with spaces, Mustache and Handlebars tags (`{{#each items}}`, `{{ name }}`, `{{/each}}`) and JSON-like text pass through unchanged, so a template can sit inside text another engine renders later. Write `{{person.firstName}}` without spaces to have Phoney fill it. Inside an expression, braces and quotes in the arguments don't end it: `{{string.alpha({length: {min: 4, max: 8}})}}`.
- Typed results (`airline.airport`, `finance.currency`, `color.hsl`…) are written in their usual text form. `TemplateFunctions.Names` lists every function.

## Objects

<!-- snippet: readme-objects -->
```csharp
var customers = Fake.For<Customer>()
    .Locale("sv")
    .Seed(42)                                                     // reproducible
    .With(x => x.LoyaltyPoints, f => f.Random.Int(0, 5_000))      // value from a factory
    .With(x => x.Status, CustomerStatus.Active)                    // fixed value
    .With(x => x.Email, (f, x) => f.Internet.Email(x.FirstName, x.LastName, provider: "example.se")) // depends on the object
    .With(x => x.Address, Fake.For<Address>().Locale("de"))        // nested generator
    .Unique(x => x.Email)                                          // never the same email twice
    .Ignore(x => x.InternalNotes)
    .Generate(100);                                                // also: Generate(), Stream(), GenerateParallel(n)
```
<!-- end snippet -->

- **Supported shapes**: classes, records and structs (the constructor with most parameters is used), `init` and `required` members, public fields, nested objects (closed generic classes such as `Paged<Order>` too), interfaces and abstract classes (through [subtypes](#interfaces-and-subtypes)), arrays, lists, sets, dictionaries and [more collection types](#collection-types), enums, nullable types, `byte[]`, `Memory<byte>`, `T[,]`, tuples, `KeyValuePair<K,V>`, and `Guid`, the date and time types, `Uri`, `IPAddress`, `Version`, `Rune` and every numeric type (`Half`, `Int128`, `BigInteger` and `nint` included).
- **Asked for directly**, a value type, a collection or an interface gets a value too: `Fake.One<Guid>()`, `Fake.Many<int>(10)`, `Fake.One<List<Customer>>()` (1–3 customers), `Fake.For<IShape>().Subtype<IShape, Circle, Square>().Generate()`. `Fake.One(type)` and `Fake.Many(type, count)` take a `Type` known only at runtime.
- **What is left alone**: framework types without a generator keep their default (a struct such as `JsonElement` its zero value, a class such as `Stream`, `Task<T>` or `JsonNode` `null`), as do arrays of more than two dimensions. `CultureInfo` and `TimeZoneInfo` depend on the machine, which would break the promise that a seed gives the same data everywhere; set them with `.With(...)`.
- **Cycles** (`Customer → Order → Customer`) stop with `null`, or point back at the containing object with [`WithBackReferences()`](#back-references); [`WithParentKey`](#parent-keys) copies keys into foreign keys. Elements that can't be created are left out of collections. `MaxDepth(n)` (default 4) bounds nesting, `CollectionSize(min, max)` (default 1–3) sizes collections (`MinCollectionSize(n)`/`MaxCollectionSize(n)` set one bound and keep the other, from the generator or `Fake.Defaults`), `NullProbability(p)` (default 0) leaves nullable members null.
- **Uniqueness**: `Unique(x => x.Email, maxAttempts)` keeps a member unique across everything the generator instance creates. A member that comes from the object's identity (names, email, address, birthdate…) is not drawn again on its own: on a duplicate the whole object is generated again, so the email still belongs to the name.
- **Unique combinations**: `Unique(x => new { x.UserId, x.RoleId })` makes the combination unique while each member may repeat, for join tables and per-tenant keys such as `new { x.TenantId, x.Email }`. The combination is read from the finished object (after rules that depend on it), and an object whose combination was produced before is generated again as a whole, so objects without a duplicate are the ones you would get without the rule.
- **Generators are immutable**: every method returns a new generator, so you can share them and derive variants: `var admins = users.With(u => u.Role, "Admin");`.
- **Order**: constructor arguments, then members (base class first; fields, then properties, in declaration order; read-only collections last), then rules that depend on the object (in the order added), then `AfterCreate` actions. `CreateWith(f => new Customer(...))` replaces construction.
- **Optional constructor parameters** (`int priority = 3`) get generated values like any member. `WithParameterDefaults()` gives them the default their type declares instead, in nested objects too; a rule, path rule, feed, `Unique` or `Where` on the member still decides it. A default draws nothing, so the members after it get other values than without the option.
- **Strict mode**: `.Strict()` throws when a scalar member has neither a rule, a convention nor a data annotation, so new members can't silently get meaningless data. The analyzer reports the same at compile time (**PHONEY004**) for chains like `Fake.For<T>().Strict()…Generate()`; it can't see app-wide `Fake.Conventions`.
- **App-wide defaults**: set a generation setting once for every generator, `Fake.One`/`Many`, nested objects and `[FakeData]`/`[FakeCheck]` parameters:

  <!-- snippet: readme-defaults -->
  ```csharp
  Fake.Defaults.Strict = true;            // at startup: a module initializer, an assembly-level test hook
  Fake.Defaults.CollectionSize = (0, 5);
  Fake.Defaults.BackReferences = true;    // also NullProbability, MaxDepth, CausalTimelines, ParameterDefaults, NameConventions; Reset()
  ```
  <!-- end snippet -->

  Anything more specific wins: a setting on the generator (`.CollectionSize(2, 2)`, also inside `Fake.Generators.Configure<T>`), `PhoneyOptions` in DI, and an attribute option you set. Like conventions they are read when a generator is first used, and they are process-wide. With nothing set, generated data is the same as before. PHONEY004 doesn't see `Fake.Defaults.Strict`.

### One member, several rules

`Member` selects a member once and gives it its rules in a lambda. The lambda only offers what the member's type can take, so the editor's completion list is short, and the compiler tells you which rules fit:

<!-- snippet: readme-member-view -->
```csharp
var customers = Fake.For<Customer>().Seed(7)
    .Member(c => c.Tier, m => m.OneOf((Tier.Standard, 80), (Tier.Silver, 15), (Tier.Gold, 5)).Where(t => t != Tier.Gold, 50))
    .Member(c => c.LoyaltyPoints, m => m.Normal(2_000, 600, min: 0).Unique())   // Normal: only on number members
    .Member(c => c.Id, m => m.Sequence(i => (int)i + 1))
    .Member(c => c.InternalNotes, m => m.Ignore())
    .Generate(50);

var users = Fake.For<User>()
    .Member(u => u.Roles, m => m.SubsetOf(roles, (1, 2)))                       // SubsetOf: only on collection members
    .Generate(10);
```
<!-- end snippet -->

- **The same rules**: `m.Is(v)` is `With(member, v)`, `m.From(…)` the factory `With`s (also `(f, x) => …` and a nested generator), `m.OneOf`, `m.SubsetOf` and `m.Normal` are `WithOneOf`, `WithSubsetOf` and `WithNormalDistribution`, and `Unique`, `Where`, `Sequence`, `Cycle`, `Invalid`, `Boundary` and `Ignore` keep their names. The objects are the ones the flat calls give, seed for seed, in both models.
- **By type**: `Normal` is offered for number members (also nullable ones) and `SubsetOf` for arrays, lists, sets and the list interfaces. The other rules fit every member.
- **Order and precedence** work as in the flat chain: a later rule that gives the member its value replaces an earlier one (`m.OneOf(a).Is(b)` keeps `Is(b)`), and `Unique` and `Where` combine with it. Paths work too: `.Member(i => i.Lines.Each().Sku, m => m.From(f => f.Commerce.Ean13()))`.
- **Analyzers** read through the lambda: strict mode (PHONEY004), rules the runtime rejects (PHONEY007), replaced rules (PHONEY008), constant arguments (PHONEY011) and dropped results in a block lambda (PHONEY005).
- The flat methods stay. They are the shortest way to give a member one rule; `Member` pays off from the second rule on.

### Values that agree

Within one object, related members describe the same thing:

- **One person**: `FirstName`, `LastName`, `Email`, `Username`, `Avatar` and `Gender`/`Sex` enums belong together, and `Age` matches `BirthDate`/`DateOfBirth`. An age you give (`With(x => x.Age, 30)`, or a kept `Age` when populating) is the age the birthdate is drawn for. A constant counts in any member order, a factory when `Age` is declared before the birthdate.
- **One address**: `Street`, `City`, `ZipCode`, `State`, `Country` and `CountryCode` come from one address; for country locales (`de_AT`, `en_US`…) the country is the locale's own. In a language-wide locale (`en`, `de`, `sv`…) the country and the code are drawn, and still name the same country where Phoney can match the locale's country names to codes (English, German and Swedish). A country or code you give with a rule, or keep when populating, decides the other in every locale (a constant in any member order, a factory when its member comes first): `CountryCode = "SE"` gives `"Schweden"` in `de` and `de_AT`, `"Sverige"` in `sv` and `"Sweden"` in `en_US`, and a given `"Schweden"`, `"Sverige"` or `"Sweden"` gives `"SE"`. In a language without a table yet (`fr`, `es`…) a given code gets its English name, and a name only in that language can't decide the code.
- **One timeline**: the first "created" date (`CreatedAt`, `RegisteredAt`, `StartDate`…) is when the object was created, "updated" dates (`UpdatedAt`, `LastLogin`…) fall between it and the reference date, and future dates (`ExpiresAt`, `DueDate`) come after both. A creation date you give with a constant rule or a kept value counts in any member order. A factory (`With(x => x.CreatedAt, f => …)`) is produced in member order, so declare the creation date before the dates that follow it, or use a constant: a factory `CreatedAt` declared after `UpdatedAt` comes too late for `UpdatedAt` to follow it.
- **One timeline per graph**: `WithCausalTimelines()` creates each nested object between the creation of the object that contains it and the reference date, so an order is never older than its customer and a payment never older than its invoice. Each object still draws one creation date, only from a narrower range, so the other members keep their values (a parent without a "created" member draws its date when its first child asks for it, which moves the values after it). The bound is the parent's creation date: a constant rule on its `CreatedAt` or a value `Populate` keeps sets it, and a factory or custom convention sets it when that member is produced before the nested object.

Across objects, `WithOneOf` links to data you generated already, optionally with weights, and `WithSubsetOf` gives a collection member its own random subset of values:

<!-- snippet: readme-one-of -->
```csharp
var orders = Fake.For<Order>()
    .WithOneOf(o => o.CustomerId, customers, c => c.Id)                                                        // an existing customer's id
    .WithOneOf(o => o.Status, (OrderStatus.Paid, 70), (OrderStatus.Shipped, 25), (OrderStatus.Cancelled, 5))   // 70 %, 25 %, 5 %
    .WithOneOf(o => o.Country, countries, populations)                                                         // values and weights
    .WithOneOf(o => o.SalesRepId, reps, r => r.Id, r => r.Seniority)                                             // existing objects, weighted
    .Generate(1000);

var users = Fake.For<User>().Seed(1)
    .WithSubsetOf(u => u.Roles, roles, 2)                                // two of the roles, never the same one twice
    .WithSubsetOf(u => u.Tags, tags, (1, 3))                             // one to three; arrays, sets and list interfaces work
    .WithSubsetOf(u => u.Badges, badges, new[] { 80.0, 15, 4, 1 }, 2)   // heavier values are more likely to be in it
    .Generate(100);
```
<!-- end snippet -->

- **Weights** are relative (70/25/5 is 14/5/1) and a weight of zero is never picked; a negative, non-finite or missing weight throws when the rule is added. A pick is one random number and a binary search.
- **A subset** is made of distinct positions of the list, in list order, with every value equally likely (Floyd's algorithm). With weights, values are taken one at a time by weight among those left, so a subset of one is a plain weighted pick; this costs one pass over the list per value, unnoticeable up to a few thousand values.
- Item *n* is the same however you generate, and the size can't be larger than the values (with a weight above zero).

### Collection types

Besides arrays, `List<T>`, `HashSet<T>`, `Dictionary<K,V>` and their interfaces, members of the immutable, frozen, sorted, concurrent, observable and read-only collections, queues, stacks and `LinkedList<T>` are generated too:

<details>
<summary>All collection types</summary>

| Built like a list | Built like a set | Built like a dictionary |
|---|---|---|
| `ImmutableArray<T>`, `ImmutableList<T>`, `IImmutableList<T>` | `ImmutableHashSet<T>`, `IImmutableSet<T>`, `ImmutableSortedSet<T>` | `ImmutableDictionary<K,V>`, `IImmutableDictionary<K,V>`, `ImmutableSortedDictionary<K,V>` |
| `ReadOnlyCollection<T>`, `Collection<T>`, `ObservableCollection<T>` | `SortedSet<T>` | `SortedDictionary<K,V>`, `SortedList<K,V>` |
| `Queue<T>`, `Stack<T>`, `LinkedList<T>` | `FrozenSet<T>` | `FrozenDictionary<K,V>` |
| `ConcurrentBag<T>`, `ConcurrentQueue<T>`, `ConcurrentStack<T>` | | `ConcurrentDictionary<K,V>`, `ReadOnlyDictionary<K,V>` |
| `ImmutableQueue<T>`, `IImmutableQueue<T>`, `ImmutableStack<T>`, `IImmutableStack<T>` | | |

</details>

Each is built exactly like its `List<T>`, `HashSet<T>` or `Dictionary<K,V>` counterpart and converted, so a seed gives the same elements whichever type holds them, and sizes, annotations, rules and `Populate` work the same.

**Read-only collections are filled in place.** A collection with a getter only (`public List<Line> Lines { get; } = [];`), a private setter or a `readonly` field gets its generated elements added to the collection the object already holds:

- Works for the collections that can be added to (`List<T>`, `IList<T>`, `ICollection<T>`, `HashSet<T>`, `ISet<T>`, `Collection<T>`, `ObservableCollection<T>`, `SortedSet<T>`, `LinkedList<T>`, `Dictionary<K,V>`, `IDictionary<K,V>`, `SortedDictionary<K,V>`, `SortedList<K,V>`, `ConcurrentDictionary<K,V>`); others, a property that holds `null` and a collection that is read-only at runtime are left alone.
- Rules work as for any member, but `With(x => x.Lines, list)` **adds** the elements, and a rule that depends on the object is rejected because there is nothing to set.
- They are drawn **after all other members**, so existing seeds are unchanged. `Populate` fills the empty ones; `PopulateMode.All` replaces their elements.

### Rules for nested members

A rule can name a member of a nested object with a path, so you don't need a generator for the whole object just to change one value:

<!-- snippet: readme-path-rules -->
```csharp
var invoices = Fake.For<Invoice>()
    .With(i => i.Billing.City, "Oslo")                          // this address only: Shipping is another position
    .With(i => i.Billing.Contact.Phone, f => f.Random.ReplaceSymbols("+47 ## ## ## ##"))
    .With(i => i.Lines.Each().Sku, f => f.Commerce.Ean13())     // every element of a list, array or set
    .With(i => i.ByCode.Values.Each().Quantity, 1)              // every value of a dictionary
    .Ignore(i => i.Lines.Each().Supplier!.Email)
    .Invalid(i => i.Lines.Each().Quantity)                      // see "Invalid and boundary data"
    .Generate(10);
```
<!-- end snippet -->

- **Which rules**: `With`, `WithOneOf`, `WithSubsetOf`, `WithNormalDistribution`, `Ignore`, `Invalid` and `Boundary`. `Unique` and rules that depend on the object belong to the generated object, so a path throws an `ArgumentException` (and the analyzer reports **PHONEY007**).
- **A position, not a type**: `Billing.City` and `Shipping.City` are both addresses, and only the first is changed. For every object of a type, use [`WithGeneratorFor`](#type-wide-generators). `Each()` is only a marker for "every element" and can't be called; `x.Lines[0]` is rejected.
- **Checked when the generator is first used**: a member that doesn't exist or can't be set throws an `InvalidOperationException` that names the path. Below an interface or abstract class the picked subtype decides.
- **Precedence**: a rule for the member itself (`With(i => i.Billing, generator)`), `WithGeneratorFor` and `Fake.Generators` create the whole object with their own rules, so path rules inside it don't apply. `Populate` uses them for the nested objects it creates.

### Interfaces and subtypes

Members declared as an interface, an abstract class or a base class are generated as one of their subtypes:

<!-- snippet: readme-subtypes -->
```csharp
var drawings = Fake.For<Drawing>()
    .Subtype<IShape, Circle>()               // every IShape in the object graph is a Circle
    .Subtype<IAnimal, Cat, Dog>()            // one of Cat or Dog, picked at random (reproducible with a seed)
    .With(d => d.Logo, Fake.For<Square>())   // one member with its own generator of a subtype
    .Generate(10);

Fake.Subtypes.Add<IShape, Circle, Square>(); // app-wide, for generators created afterwards (also Remove<IShape>() and Clear())
```
<!-- end snippet -->

- **`[JsonDerivedType]` works out of the box**: the derived types listed for System.Text.Json are the default subtypes.
- **Precedence**: the generator's `Subtype`, then `Fake.Subtypes`, then `[JsonDerivedType]`. Without any, an interface or abstract member stays `null` (and is left out of collections), and `Fake.One<IShape>()` throws with how to register one. A concrete base class is generated as itself unless you map it (`.Subtype<Vehicle, Truck>()`).
- Up to four subtypes fit the type arguments; pass more as types: `.Subtype<IShape>(typeof(Circle), typeof(Square), …)`. `Populate` fills an existing object as its runtime type.
- With the source generator, `[FakeSubtype<IShape, Circle>]` registers the subtype app-wide and generates its model. In Native AOT apps every subtype needs a generated model.

### Type-wide generators

`WithGeneratorFor` configures a **type**: every nested object of that type in the graph, in a member, a collection or a dictionary, at any depth, comes from the generator you give it:

<!-- snippet: readme-type-generators -->
```csharp
var orders = Fake.For<Order>()
    .WithGeneratorFor(Fake.For<Address>().Locale("de").With(a => a.Country, "Germany"))   // Order.Billing, Order.Shipping, Customer.Home…
    .WithGeneratorFor<IPayment, Card>(Fake.For<Card>().With(c => c.Network, "Visa"))       // an interface, from a generator of a subtype
    .Generate(100);

Fake.Generators.Add(Fake.For<Address>().Locale("sv"));   // app-wide, also for [FakeData] parameters (Remove<T>(), Clear())
```
<!-- end snippet -->

**Set a type up once** with `Fake.Generators.Configure`: the configuration is used for every object of the type, wherever it is made.

<!-- snippet: readme-configure -->
```csharp
// at startup: a module initializer, a test setup hook, Program.cs
Fake.Generators.Configure<Customer>(g => g
    .With(c => c.Age, f => f.Number.Int(18, 65))
    .Unique(c => c.Email));

var adult = Fake.One<Customer>();                       // Fake.One, Many, For, ForGenerated and Populate
var order = Fake.One<Order>();                          // order.Customer, nested at any depth
// test parameters ([FakeData] Customer customer) and AddGenerator<Customer>() in DI get it too
var vip = Fake.For<Customer>().With(c => c.Tier, Tier.Gold).Generate(); // rules added here come after the configured ones
```
<!-- end snippet -->

- The delegate always gets the type's plain generator (source-generated or reflection, whichever the caller uses), so configuring again replaces the configuration, and `Add` and `Configure` share one registration per type (the last wins). `Add` keeps meaning nested objects only.
- A configured `Locale` or `ReferenceDate` wins over `Fake.Seeded`; the seed always comes from where the object is made, so a configuration can't set one. Each `Fake` call starts with fresh `Unique` values; nested objects share one generator.
- Refused, with a message that says what to do: interfaces and abstract classes (configure a subtype), `Seed`, `Sequence`, `Cycle`, `WithFeed` and `VerifyRules` in the delegate, and a delegate that asks for its own type (`_ => Fake.For<Customer>().With(…)`, directly or through another type's configuration), which would run the configuration again without end; configure the generator the delegate gets. PHONEY004 doesn't see app-wide configurations, so put `.Strict()` inside `Configure` rather than in a chain the configuration covers.

- **Precedence**: a rule for the member wins over the type's generator, which wins over subtypes and the type's model. A generator's own `WithGeneratorFor` wins over `Fake.Generators`, and the innermost registration wins inside a nested generator's graph.
- **Self-contained**: the generator brings its own rules, locale, conventions and `Unique` sets, and inherits the reference date. The root object always comes from the generator you call `Generate` on.
- Only objects can be registered; scalars come from rules and conventions, so `WithGeneratorFor<string>` throws and points to `WithConvention`. `Fake.ForGenerated<Address>()` gives the AOT-safe generator to register.

### Back-references

With navigation properties in both directions (`Order.Lines`, `OrderLine.Order`) a cycle stops with `null` by default. `WithBackReferences()` closes it, like an ORM would:

<!-- snippet: readme-back-references -->
```csharp
var orders = Fake.For<Order>().WithBackReferences().Generate(10);
var parent = orders[0].Lines[0].Order;   // the very same order (ReferenceEquals), not null
```
<!-- end snippet -->

- Every member still `null` after creation, whose type an object above it satisfies, gets the **nearest** such object, through settable members, collections and dictionary values. Members that have a value are kept, and constructor-only members are left alone.
- Nothing is drawn, so **the rest of the data is exactly that of the same seed without it**. `Where` and `AfterCreate` see the finished graph, and `Populate` fills the missing references of an existing graph.
- The graph has real cycles afterwards: record `ToString`/`Equals` and serializers without cycle handling (`ReferenceHandler.Preserve`) may not cope.

### Parent keys

Foreign keys in nested objects are random by default, so `order.CustomerId` doesn't match `customer.Id`. `WithParentKey` copies the key down, so a generated aggregate joins up, ready for a database, `DataExport` or an API mock:

<!-- snippet: readme-parent-keys -->
```csharp
var customers = Fake.For<Customer>()
    .WithParentKey(c => c.Orders.Each().CustomerId, c => c.Id)
    .WithParentKey(c => c.Orders.Each().Lines.Each().OrderId, (Order o) => o.Id)   // the nearest Order above each line
    .Generate(100);
```
<!-- end snippet -->

- The parent is the generated object, or with a typed parameter (`(Order o) => …`) the **nearest** object of that type above the foreign key. Paths go through nested objects, collections and dictionary values; objects on the path must be classes.
- The keys are set on the finished object, after rules that depend on it and `WithBackReferences`, before `Where`, `Unique` and `AfterCreate` see it, so a key that a rule (`Sequence(c => c.Id, …)`) gives the parent is the one copied.
- Nothing is drawn, so **the rest of the data is exactly that of the same seed without it**. `Populate` sets the keys of an existing graph.

### Conditions with `Where`

`Where` keeps only the objects that satisfy a condition, and `Where(x => x.Member, condition)` draws just that member again, which is cheaper:

<!-- snippet: readme-where -->
```csharp
var bigOrders = Fake.For<Order>().Seed(1)
    .Where(o => o.Total > 100)                                   // the whole object is generated again until it holds
    .Where(o => o.Status != OrderStatus.Cancelled)               // several conditions must all hold
    .Where(o => o.Reference, r => !r.StartsWith("TEST"))         // only Reference is drawn again
    .Generate(50);
```
<!-- end snippet -->

- **Same seed, same data**: an object that already satisfies the condition is the one you get without it, and retries draw from a seed derived from the seed, the position and the attempt, so item *n* stays the same however you generate.
- **The object condition sees the finished object** (dependent rules and `AfterCreate` have run). It is meant for conditions most objects meet: after `maxAttempts` (default 1000) it throws and suggests setting the members with `With(...)`. Rejected objects have used up their `Unique` values.
- **Member conditions** apply to the generated object's own members (not paths). A member that is ignored, set from the object or created by `CreateWith` has nothing to draw again, and identity members (names, email, address, birthdate, national id…) have one value per object, so both throw: filter the object instead.
- Nested generators filter what they create. `Populate` supports object conditions with `PopulateMode.All` only; `InvalidCases()` and `BoundaryCases()` ignore conditions.

### Checking that rules apply

A rule that names a position in the graph can silently do nothing: `.With(x => x.Lines.Each().Sku, "A")` when the lists are empty, a path below a member that another rule replaced, or a `Subtype` for an interface nothing uses. `VerifyRules()` turns that into a failure:

<!-- snippet: readme-verify-rules -->
```csharp
var invoices = Fake.For<Invoice>().Seed(1)
    .With(i => i.Billing.City, "Oslo")
    .Subtype<IPayment, Card>()
    .WithConvention<string>(n => n.EndsWith("Code"), f => f.Random.ReplaceSymbols("??-###"))
    .VerifyRules()
    .Generate(20);      // a rule that applied to none of the 20 invoices throws an InvalidOperationException naming it
```
<!-- end snippet -->

- **Checked**: path rules, `Subtype`, `WithGeneratorFor` and `WithConvention`, the rules whose reach depends on the graph. A rule counts once it applied to any object of this generator instance, over all its calls.
- **When generation ends**: after `Generate`, `GenerateParallel` and `Populate` (not for zero objects). `Stream()` never ends, so it throws `NotSupportedException`, and a verifying generator can't be nested (call `VerifyRules(false)` on it).

### Normally distributed numbers

Measurements, scores, ages and durations cluster around an average. `WithNormalDistribution` gives a number member that shape:

<!-- snippet: readme-normal -->
```csharp
var people = Fake.For<Person>().Seed(1)
    .WithNormalDistribution(p => p.Height, mean: 175, standardDeviation: 8)             // 184.81, 171.03, 184.82…
    .WithNormalDistribution(p => p.Iq, 100, 15)                                         // whole numbers for int members
    .WithNormalDistribution(p => p.Lines.Each().Pulse, 70, 8, min: 40, max: 120)        // a value outside the limits is drawn again
    .Generate(1000);

var iq = faker.Number.Normal<int>(100, 15);          // also Normal(), faker.Random.Normal() and {{number.normal(50, 5)}}
```
<!-- end snippet -->

- **Any numeric type** and its nullable form. Whole-number types are rounded, others get two decimals (`decimals: 0` to 15), and a value the type can't hold saturates, so give limits for `byte` near 255.
- **Limits cut the bell off, they don't flatten it**: values outside are drawn again, and after 100 misses the nearest limit is returned. `[Range]` is not read, because rules win over annotations.
- **Reproducible everywhere**: two draws per value and no state, and the Box–Muller logarithm and cosine use `+ - * /` only, so a seed gives the same numbers on every platform (a test pins exact values).

### Numbering and cycling

<!-- snippet: readme-sequence -->
```csharp
var tickets = Fake.For<Ticket>().Seed(1)
    .Sequence(t => t.Code, i => $"T{i + 1:D4}")                       // T0001, T0002, T0003…
    .Cycle(t => t.Queue, ["north", "south", "east"])                  // north, south, east, north…
    .Generate(100);
```
<!-- end snippet -->

The value depends on the object's position: the first object is 0 and the numbers continue over calls, whatever the seed, the batch size, `GenerateParallel` or `Stream()`, and a `Where` retry keeps its position. Only members of the generated object take these rules, and a generator with them can't be nested (every nested object would be 0). The object's own `Id` already counts 1, 2, 3… by [convention](#conventions).

### Lifecycles

A status is rarely random: an order is paid before it ships, and a cancelled one stays cancelled. `Lifecycle` declares the states and the transitions between them, and every object walks there from the start:

<!-- snippet: readme-lifecycle -->
```csharp
var orders = Fake.For<Order>().Seed(1)
    .Lifecycle(o => o.Status, l => l
        .From(OrderStatus.Pending).To(OrderStatus.Paid, 4).To(OrderStatus.Cancelled, 1)   // staying pending weighs 1
        .From(OrderStatus.Paid).To(OrderStatus.Shipped))                                   // a cancelled order stays cancelled
    .Generate(1000);                                    // about 1/6 pending, 1/6 cancelled, 1/3 paid, 1/3 shipped

var mix = Fake.For<Order>().Seed(1)
    .Lifecycle(o => o.Status, l => l
        .From(OrderStatus.Pending).To(OrderStatus.Paid).To(OrderStatus.Cancelled)
        .From(OrderStatus.Paid).To(OrderStatus.Shipped)
        .EndsIn(OrderStatus.Shipped, 80).EndsIn(OrderStatus.Cancelled, 20))                // exactly this mix
    .Generate(1000);
```
<!-- end snippet -->

- **The walk**: the first `From` is the start (or `.Start(state)`). At each state an object stays, with weight 1 next to the transitions' weights (`.Stays(0)` makes it move on), or takes a transition. A state with no way out is final, and `MaxTransitions(n)` (16 by default) ends a walk round a cycle.
- **`EndsIn`** draws the end state first, by weight, and walks there, so the mix is exactly what you ask for.
- **Checked when added**: a state the start can't reach, a transition given twice, a weight that isn't positive, an enum value that isn't defined, an end state that can't be reached in time and a `Stays` that can't matter (with `EndsIn`, or on a state with no way out) throw at once. States can be enums, strings or any type compared by value.
- **One path per object**: `Where` and `Unique` on the status generate the whole object again, a later rule for the member replaces the lifecycle, and nested members take it too (`o => o.Lines.Each().Status`). Shrinking a failing `Check` heads for the start state.

The dates agree with the status too. Each transition takes time, and a date member named after a state gets the time the object entered it:

<!-- snippet: readme-lifecycle-stamps -->
```csharp
var purchases = Fake.For<Purchase>().Seed(1)
    .Lifecycle(p => p.Status, l => l
        .From(OrderStatus.Pending).To(OrderStatus.Paid, after: (TimeSpan.FromMinutes(5), TimeSpan.FromDays(2))).To(OrderStatus.Cancelled)
        .From(OrderStatus.Paid).To(OrderStatus.Shipped)
        .Stamp(OrderStatus.Shipped, p => p.Dispatched))  // a member with another name
    .Generate(100);

// PaidAt and ShippedAt are found by name: set when the purchase got there, null when it didn't.
// CreatedAt <= PaidAt <= ShippedAt <= reference date, and UpdatedAt is the last of them.
```
<!-- end snippet -->

- **Stamps**: a `DateTimeOffset`, `DateTime` (UTC) or `DateOnly` member named `{State}At`, `{State}On` or `{State}Date` (any case), or one tied to a state with `.Stamp(state, o => o.Member)`, gets the time the object last entered that state, and `null` when it never did. The start state's stamp is the creation time. A member that can't be `null` must be stamped by a state every object reaches; otherwise make it nullable or `Ignore` it. A member with its own rule keeps it: a rule added after the lifecycle replaces its `Stamp`, while a `Stamp` of a member that already has a rule, or that another lifecycle already stamps, throws when the lifecycle is added. NodaTime members work with `Phoney.NodaTime`.
- **Gaps**: each transition happens a gap after the state before it, drawn from `after: (min, max)` (an hour to a week by default) from the object's creation time on. When the gaps would pass the reference date they are all scaled down by one factor, so the last transition lands on it at the latest.
- **Updated**: on an object with a lifecycle, the "updated" member (`UpdatedAt`, `ModifiedOn`…) is the time of the last transition, or the creation time when there was none.

`GenerateHistory` gives the same objects with the story behind each one, for an audit log, an event table or a test of code that replays events:

<!-- snippet: readme-lifecycle-history -->
```csharp
var histories = Fake.For<Purchase>().Seed(1)
    .Lifecycle(p => p.Status, l => l
        .From(OrderStatus.Pending).To(OrderStatus.Paid).To(OrderStatus.Cancelled)
        .From(OrderStatus.Paid).To(OrderStatus.Shipped))
    .GenerateHistory(100);

foreach (var history in histories)
{
    Purchase purchase = history.Object;                     // exactly what Generate(100) gives
    foreach (var t in history.Of(p => p.Status))            // Pending → Paid at …, Paid → Shipped at …
        auditLog.Add($"{purchase.Id} {t.Path}: {t.From} → {t.To} at {t.At:u}");
}
```
<!-- end snippet -->

- **History**: `History<T>` has the `Object` (the one `Generate` makes at the same position, with no extra draws), its `Created` time and the `Transitions` of every lifecycle in its graph, nested objects, collection elements and objects from `WithGeneratorFor` or `Fake.Generators.Configure` included, earliest first. Those can bring the only lifecycle: the root needs none of its own. Each transition has the `Member`, its `Path` from the root (`Lines[2].Status`), the `Owner` object, `From`, `To` and `At`.
- **`Of(o => o.Status)`** picks one lifecycle's transitions, typed (`o => o.Lines.Each().Status` for those of every line). The start state isn't a transition: the object is in it from `Created`.

Objects you already have and objects that break the rules work with lifecycles too:

<!-- snippet: readme-lifecycle-populate -->
```csharp
var shop = Fake.For<Purchase>().Seed(1)
    .Lifecycle(p => p.Status, l => l
        .From(OrderStatus.Pending).To(OrderStatus.Paid).To(OrderStatus.Cancelled)
        .From(OrderStatus.Paid).To(OrderStatus.Shipped));

var shipped = shop.Populate(new Purchase { Status = OrderStatus.Shipped });  // walked into Shipped: PaidAt and ShippedAt are set

foreach (var invalid in shop.InvalidCases().Where(c => c.Member == "Status"))
    IsValid(invalid.Value).ShouldBeFalse(invalid.ToString());               // "Status: PaidAt is earlier than the object's creation", …
```
<!-- end snippet -->

- **Populate**: a status that is set is kept, and the object walks into it (as with `EndsIn`, without drawing an end), so the stamps on the way agree with it. A status the lifecycle doesn't have, or can't reach within `MaxTransitions`, throws; `PopulateMode.All` draws a new one. A stamp that is set stays as it is.
- **Invalid**: `Invalid(o => o.Status)` and `InvalidCases()` keep the lifecycle and break one stamp: a stamp earlier than the object's creation, a state the object entered without its stamp (nullable stamps only) or a stamp of a state it never entered. Each object walks into the state its case needs. A stamp with a rule of its own is left alone, and there are no boundary cases.
- **Analyzers**: a lifecycle written with constant states is checked as you type, with the same rules the runtime uses: **PHONEY013** when it can't work (an unreachable state, a duplicate transition, an end state too far away, a `Stays` that can't matter, `GenerateHistory` without a lifecycle) and **PHONEY014** when a stamp can't be filled (a `DateTime PaidAt` while some orders are never paid) or could never apply (its member already has a rule or another lifecycle's stamp). Strict mode (**PHONEY004**) counts the status and its stamps as covered.

### Filling in existing objects

`Populate` fills in an object you already have, with the same conventions, rules and annotations as `Generate`:

<!-- snippet: readme-populate -->
```csharp
var order = Fake.Populate(new Order { CustomerId = 42 });         // CustomerId stays 42, everything else is filled
generator.Populate(existing, PopulateMode.All);                   // regenerate every member that isn't ignored
List<Customer> filled = generator.Populate(customers);            // many at once, each from its own place in the seeded sequence
```
<!-- end snippet -->

- **`MissingOnly`** (the default) fills members that hold their default (`null`, `0`, `false`, `Guid.Empty`, an empty string or collection), keeps the others and populates set nested objects member by member. A deliberate `false` or `0` counts as unset: protect it with `.Ignore(...)`.
- Kept values shape the generated ones: with a set `FirstName`, `BirthDate` or `Age`, the email, username, age and birthdate match them.
- Dependent rules and `AfterCreate` run afterwards, `CreateWith` is ignored, records are filled through `init`, and a struct is populated as a copy (use the return value). With a seed, `Populate(new T(), PopulateMode.All)` gives exactly what `Generate()` gives.

### Data tied to a key

The same key gives the same values in every run, process and machine, whatever was generated before and whether or not anything is seeded. That makes stable stand-ins for real data, for example to copy production data to a test system without the personal details while joins still work:

<!-- snippet: readme-keyed -->
```csharp
string name = Fake.Keyed("customer:42").Person.FullName();     // always the same name for customer 42
Faker faker = new Faker("sv").Keyed(user.Email);                // from any faker
Customer c = Fake.For<Customer>().GenerateFor("customer:42");   // the whole object for a key
List<Order> orders = Fake.For<Order>().Keyed("customer:42").Generate(3);   // the key's own sequence; the first is GenerateFor's

using (Fake.ForKey("customer:42"))                               // a scope, like Fake.Seeded and Fake.Fork
{
    Customer same = Fake.One<Customer>();                        // the same stand-in as GenerateFor, however often you ask
    List<Order> his = Fake.Many<Order>(3);                       // the same as Keyed("customer:42").Generate(3)
    string sameName = Fake.Person.FullName();                    // the same as Fake.Keyed("customer:42").Person.FullName()
}

List<Customer> masked = Fake.For<Customer>()
    .Ignore(x => x.Id)                                           // keep what isn't personal
    .Pseudonymize(customers, x => x.Email);                      // the same real email gets the same fake person in every table
```
<!-- end snippet -->

- `Pseudonymize` reads the key, then regenerates every member that isn't ignored, so the stand-in's names, email, address and birthdate agree.
- The key becomes a seed with `SeededRandom.KeySeed` (FNV-1a and SplitMix64, never the per-process `string.GetHashCode`), mixed with the generator's `Seed` when there is one; keyed dates are relative to `DefaultSeededReferenceDate`.
- **Reproducible, not secret**: anyone who knows a key can compute its stand-in. When it must not lead back, key on a keyed hash with a secret kept out of the data (`HMACSHA256.HashData(secret, …)`).
- `Unique` can't be combined with keys (a key that comes again must give the same object), and a keyed object is position 0 for `Sequence` and `Cycle` (the ones after it in `Keyed(key).Generate(n)` count on from there).
- `Fake.ForKey(key, locale)` nests with `Fake.Seeded` and `Fake.Fork`, and the innermost scope decides: a fork inside a keyed scope forks the keyed values and gives its objects seeded draws. A generator's own `Seed` is mixed into the key, a locale, date or clock it has of its own (`Fake.Generators.Configure`) wins, and a keyed generator can't be a nested generator.

### Data from CSV and JSON

`WithFeed` fills members from the rows of a CSV or JSON file, for data you want to control (a product catalogue, real-looking test accounts) while the rest is generated. The generator can also write what it generates:

<!-- snippet: readme-feeds -->
```csharp
var feed = DataFeed.FromCsvFile("customers.csv");        // also FromCsv(text), FromJson(text), FromJsonFile(path)
var customers = Fake.For<Customer>().WithFeed(feed).Generate(100);                         // rows 1, 2, 3… and round again
var sample = Fake.For<Customer>().Seed(7).WithFeed(feed, FeedOrder.Random).Generate(100);  // a reproducible random row each

Fake.For<Customer>().Seed(1).WriteCsvFile("customers.csv", 500);
string json = Fake.For<Customer>().ToJson(10);                   // also WriteJsonFile(path, n), WriteJson(stream, n)
string csv = Fake.For<Customer>().ToCsv(100, delimiter: ';', columns: ["Id", "Email", "Country"]);
```
<!-- end snippet -->

- **One row per object**, picked by position (or by seed and position), so item *n* is the same however you generate. **Columns fill members by name**, ignoring case, spaces and underscores (`first_name` fills `FirstName`), constructor parameters included, converted with the invariant culture. A `DateTimeOffset` without an offset is UTC and a `DateTime` with one becomes UTC, so a feed reads the same on every machine; an enum takes a name or the number of a defined value.
- **Strict about mistakes**: an unmatched column (unless `ignoreUnknownColumns: true`), a value that doesn't fit (the message names the row, column, value and type), ragged rows, duplicate columns and unterminated quotes throw when the feed is read or first used, not mid-run.
- **Precedence**: a rule for the member wins over the feed, and the feed over conventions. Members without a column are generated independently of the row, so add the columns that must agree. A generator with a feed can't be nested.
- **Writing** gives one column per readable scalar member (nested objects and collections are left out) in UTF-8, with invariant, round-trip formats, so `DataFeed.FromCsvFile` reads the values back. CSV follows RFC 4180, and JSON is an array of flat objects.

### Validation attributes

Generated objects satisfy their data annotations, so they pass `Validator.TryValidateObject`, EF Core and ASP.NET Core validation. Annotations work on properties, fields and record parameters (`[property: Range(1, 5)]`), and an override keeps those of the member it overrides, as the validator does (unless the attribute says `Inherited = false`; an override's own `[Range]` and other single-use annotations replace the inherited one).

| Annotation | Effect |
|---|---|
| `[StringLength]`, `[MinLength]`, `[MaxLength]`, `[Length]` | string length; element count for collections; length of `byte[]`. When several apply, the strictest limits win; an email that has to be shortened or lengthened stays an email |
| `[Range]` | numbers, dates, times of day and durations within the range (`[Range(typeof(DateTime), "2020-01-01", "2020-12-31")]`, `[Range(typeof(TimeOnly), "09:00", "17:00")]`), and numbers as text for a string or as a character for a `char` (`[Range('a', 'f')]`); `MinimumIsExclusive`/`MaximumIsExclusive` leave the limit out, a decimal range narrower than 0.01 gets more decimals, and a range with no value of the member's type inside throws when generating |
| `[RegularExpression]` | a value matching the pattern: classes, groups (also named), alternation, quantifiers, anchors and `\p{L}`/`\p{Lu}`/`\p{Ll}`/`\p{N}`; with lookarounds (`(?=.*\d)`) values are generated until one matches. A pattern Phoney can't generate (backreferences, other escapes), one .NET rejects (`a**`, a count beyond `int`), groups nested more than 256 deep or a pattern that could produce more than 16 Mi characters or repetitions (`a{2000000000}`, `(){2000000000}`) throws a `FormatException` with the pattern in the message |
| `[EmailAddress]`, `[Phone]`, `[Url]`, `[CreditCard]`, `[Base64String]` | a value of that format, whatever the member is called, also with `WithNameConventions(false)` |
| `[AllowedValues]`, `[DeniedValues]` | one of / none of the listed values (for enums also their names); when the denied values leave nothing to pick, generating throws |
| `[Required]` | never `null` (even with `NullProbability`) and never empty |
| `[Compare(nameof(Password))]` | the same value as the member it names, whichever of the two comes first, also in nested objects and constructor parameters. A rule for the member wins; a rule for the other member is repeated. `Populate` keeps a value you set on either side and copies it to the other |
| `[EnumDataType(typeof(Plan))]` | a name of the enum for text (`"Pro"`), a defined value for numbers (`2`) |
| `[FileExtensions(Extensions = "pdf,docx")]` | a file name with one of the extensions (`png,jpg,jpeg,gif` when none are listed), shortened or lengthened before the dot to fit the length limits |
| `[DataType(DataType.EmailAddress)]` and the other kinds | picks the value like a member name would: `EmailAddress` is the person's email, `PhoneNumber`, `PostalCode`, `Url`, `ImageUrl`, `CreditCard`, `Password`, `MultilineText` (a paragraph), `Upload` (a file name) for text, `Currency` (a price) for numbers. It is a hint, not a rule, so a format annotation wins, `Invalid` doesn't break it, and it counts as a convention for `.Strict()` |

Annotations of your own that derive from these work too, in both models: `class SkuAttribute() : RegularExpressionAttribute("^[A-Z]{3}-[0-9]{4}$")` gives SKUs wherever `[Sku]` is used. A source-generated model constructs such an annotation in its member table (the values only exist once its constructor has run), so it must be accessible from the class with `[FakeFor<T>]`; one that isn't is left out there.

Validation attributes that derive straight from `ValidationAttribute` work too: Phoney can't know what they accept, so it draws the member again until every one of them says yes (up to 101 times, then it throws and names the attribute, so you can add a `.With(...)` rule). The other annotations still shape the value, so `[Even, Range(1, 20)]` gives the even numbers from 2 to 20. A rule for the member wins, and an attribute that needs the whole object (`RequiresValidationContext`) is left out, because one member can't be checked on its own.

A class that implements `IValidatableObject` passes its own `Validate` too: when `Booking.Validate` says "End must be after Start", a `Booking` whose end comes first is generated again like one a [`Where`](#conditions-with-where) condition rejects (up to 1000 attempts, or the smallest `maxAttempts` of the conditions), at the root, nested and in collections, through both models. A booking that passes is the one you would get without the check, so seeds only move for objects that failed. `ValidateObjects(false)` on a generator (or `Fake.Defaults.ValidateObjects = false`) turns it off; `InvalidCases`/`BoundaryCases` never check, `Populate` checks with `PopulateMode.All` only (kept values can't be made again), and `Validate` gets a `ValidationContext` without services. An object that never passes throws with its first error and how to fix it.

### Invalid and boundary data

The annotations that make objects valid also tell Phoney how to break them, so you can test that validation rejects what it should and accepts what sits right on the edge:

<!-- snippet: readme-invalid -->
```csharp
var order = Fake.For<Order>().Invalid(o => o.Quantity).Generate();            // 0 or 11 for [Range(1, 10)], everything else valid
var edge = Fake.For<Order>().Boundary(o => o.Quantity).Generate();            // 1 or 10

foreach (var c in Fake.For<Order>().Seed(1).InvalidCases())                   // every violation of every annotated member
    validator.Validate(c.Value).IsValid.ShouldBeFalse(c.ToString());          // "Quantity: above the maximum (10)"

foreach (var c in Fake.For<Order>().Seed(1).BoundaryCases())                  // every value exactly on a limit, all valid
    validator.Validate(c.Value).IsValid.ShouldBeTrue(c.ToString());           // "Name: the maximum length (50)"
```
<!-- end snippet -->

| Annotation | `Invalid` gives | `Boundary` gives |
|---|---|---|
| `[Required]` | `null`, and `""` for strings | strings: at least one character |
| `[StringLength]`, `[MinLength]`, `[MaxLength]`, `[Length]` | one character or element too few / too many | exactly the minimum / maximum |
| `[Range]` on numbers and dates | one unit (a day for dates) below the minimum / above the maximum, or the limit itself when it is exclusive | the minimum / the maximum, or the nearest value inside an exclusive limit |
| `[RegularExpression]`, `[EmailAddress]`, `[Phone]`, `[Url]`, `[CreditCard]`, `[Base64String]` | text the real validator rejects | none: they define a value, not an edge |
| `[AllowedValues]`, `[DeniedValues]` | a value that is not allowed / a denied one | none |
| `[EnumDataType]` | text that is no name of the enum, a number that is no value of it (for a flags enum, no combination of its flags) | none |
| `[FileExtensions]` | a file name with another extension | none |
| `[Compare]` on text | a value that differs from the member it names (its last character changed), the other member as in a valid object | none |

- **One change per case**: a case is the object `Generate()` gives for the seed with only that member replaced. Every case can be a test case of its own, named after what it is, through your framework's data source (`MethodDataSource` in TUnit, `MemberData` in xUnit…).
- `Invalid(member)` picks one violation per object, reproducibly, so `Generate(50)` covers them all. A member without annotations to break throws and lists the supported ones; limits beyond 100,000 are not built.

### Conventions

Member names (case and `_` ignored, trailing words matched, so `BillingCity` is a city and `HomeEmailAddress` an email) pick the generator, for example:

| Member | Value |
|---|---|
| `FirstName`, `LastName`, `FullName`, `Name` on a person-like type | names of one generated identity |
| `Email`, `Username`, `Avatar`, `Gender`/`Sex` enums | consistent with that identity |
| `Street`, `Address1`, `City`, `Zip`/`PostalCode`, `State`, `Country`, `CountryCode` | one address in the locale |
| `Phone`, `Mobile`, `Company`, `JobTitle`, `Department`, `ProductName`, `Description`, `Notes` | matching module |
| `Url`, `Website`, `Ip`, `Mac`, `UserAgent`, `Iban`, `Bic`, `CreditCard`, `Isbn`, `Vin`, `Sku`, `Token`, `Version` | matching module |
| `Id` (`int`/`long`) | 1, 2, 3… in generation order; `CustomerId` is a random reference |
| `Age` and `BirthDate`/`DateOfBirth` | matching each other |
| `Price`/`Amount`/`Total`, `Quantity`, `Rating`, `Year`, `Percentage`, `Latitude` | sensible ranges |
| `CreatedAt`, `UpdatedAt`, `ExpiresAt`/`DueDate` | an ordered timeline: past, recent, future |

`Name` and `Title` look at the declaring type (`Company.Name` is a company name, `Book.Title` a title). Anything else gets a value based on its type. Add your own:

<!-- snippet: readme-conventions -->
```csharp
Fake.Conventions.Add<string>(name => name.EndsWith("Sku"), f => f.Random.ReplaceSymbols("SKU-#####")); // app-wide
var withVat = Fake.For<Order>().WithConvention<decimal>(n => n == "Vat", f => 0.25m);           // one generator
var dated = Fake.For<Order>().WithEveryMemberOfType<DateOnly>(f => DateOnly.FromDateTime(f.Date.Past().UtcDateTime)); // every DateOnly member, whatever its name
```
<!-- end snippet -->

Conventions apply to every object in the graph, so `Order.Lines[0].Sku` is covered as well as `Order.Sku`. Explicit rules come first, then the generator's conventions, then the app-wide ones. `WithEveryMemberOfType` matches the nullable form too, doesn't apply annotations, and counts as coverage for `.Strict()`.

## Source generator and Native AOT

`Fake.For<T>()` uses reflection (with compiled delegates) unless a generated model exists. Declare the types you generate on a partial class:

<!-- snippet: readme-fake-for -->
```csharp
[FakeFor<Customer>, FakeFor<Order>]
internal static partial class TestData;
```
<!-- end snippet -->

and use them:

<!-- snippet: readme-fake-for-use -->
```csharp
var customers = TestData.Customer.Seed(1).Generate(100);                         // an ObjectGenerator<Customer>, no reflection
var customer = Fake.ForGenerated<Customer>().Populate(new Customer { Id = 42 }); // the Fake facade, trim and AOT safe
```
<!-- end snippet -->

- The generator writes a model for each listed type and every type it contains and registers them at startup, so `Fake.For<Customer>()` uses them too. **Generated and reflection models produce identical data for the same seed.**
- `Fake.For`, `One`, `Many` and `Populate` fall back to reflection and are annotated (`RequiresUnreferencedCode`/`RequiresDynamicCode`), so the compiler flags them in trimmed and AOT apps. **`Fake.ForGenerated<T>()`** is the same facade without reflection, and throws with the fix when the type has no model.
- Subtypes need models too: `[JsonDerivedType]` types get them automatically, and `[FakeSubtype<IShape, Circle>]` generates one and registers the subtype. NodaTime members are generated without reflection when `Phoney.NodaTime` is referenced.
- Generic helpers (test-data builders, factories in a shared package) can mark their type parameter with **`[FakeForTypeArgument]`**: every project that passes a concrete type for it, in a base class or an explicit generic call, gets a generated, registered model for that type without listing it in `[FakeFor]`. Type arguments inferred from method arguments are not seen.

  <!-- snippet: readme-type-argument -->
  ```csharp
  public abstract class TestDataBuilder<[FakeForTypeArgument] T> where T : class
  {
      public T Build() => Fake.ForGenerated<T>().Generate();
  }

  internal sealed class CustomerBuilder : TestDataBuilder<Customer>; // Customer gets a model
  ```
  <!-- end snippet -->

<details>
<summary>Diagnostics</summary>

| Id | Severity | Meaning |
|---|---|---|
| PHONEY001 | Error | the class with `[FakeFor]` must be `partial` |
| PHONEY002 | Warning | a type can't be generated (abstract, no public constructor, inaccessible); its members stay default |
| PHONEY003 | Error | `[FakeFor]` is inside a generic type |
| PHONEY004 | Warning | a `.Strict()` generator has scalar members without a rule, convention or annotation |
| PHONEY005 | Warning | the result of a generator method is discarded (`gen.With(...);`: generators are immutable), or of `Populate` on a struct (it returns the populated copy) |
| PHONEY006 | Warning | `Fake.Seeded(...)` is never disposed, so everything after it stays seeded; use `using var _ = Fake.Seeded(1);` |
| PHONEY007 | Warning | a rule would throw when the generator is first used: the member isn't a public settable member or constructor parameter, the selector isn't `x => x.Member`, or an object-dependent rule targets a constructor parameter |
| PHONEY008 | Warning | a rule replaces an earlier rule for the same member in the same chain, or a `WithGeneratorFor` generator / `Subtype` mapping replaces an earlier one for the same type in the same chain |
| PHONEY009 | Error | `[FakeSubtype<TBase, TSubtype>]` names an abstract type or interface, which can't be created; the registration is left out |
| PHONEY010 | Warning | a new generator with a constant `.Seed(...)` is created inside a loop, so every iteration generates the same objects |
| PHONEY011 | Warning | a constant argument is out of range and the call throws (`NullProbability(1.5)`, `CollectionSize(5, 2)`, `Generate(-1)`, `Unique(x => x.Id, 0)`, `Where(x => …, 0)`, `WithNormalDistribution(x => x.Age, 40, -5)`…) |
| PHONEY012 | Info | `Fake.For<T>()`, `One`, `Many` or `Populate` generate a type with reflection because no `[FakeFor<T>]` covers it |
| PHONEY013 | Warning | a lifecycle can't work as written and adding it throws: a transition before any `From`, a weight that isn't positive, a transition or `EndsIn` given twice, no transitions, an undefined enum value, a state the start can't reach, an end state further than `MaxTransitions`, `Stays` together with `EndsIn` or on a state with no transitions out; or `GenerateHistory` on a generator without a lifecycle (a generator registered with `Fake.Generators` can bring one, which the analyzer can't see) |
| PHONEY014 | Warning | a stamp can't be filled: the member isn't a date, isn't next to the status, is stamped twice or with a state the lifecycle doesn't have, or can't be `null` although some objects never enter its state (also a member named after a state, like `PaidAt`); or a `Stamp` that could never apply, because an earlier call gave the member a rule or another lifecycle stamps it |

The IDE offers fixes for these rules:

| Id | Fix |
|---|---|
| PHONEY001 | make the class and its containing types `partial` |
| PHONEY004 | add `.Ignore(x => x.Member)` before `.Strict()` for every member without a value |
| PHONEY005 | assign the result back: `gen = gen.With(...)`, `point = gen.Populate(point)` (when that variable, field or property can take it) |
| PHONEY006 | dispose the scope: `using var _ = Fake.Seeded(1);` |
| PHONEY008 | remove the earlier rule or registration, which has no effect |
| PHONEY009 | remove the `[FakeSubtype]` registration, which the generator leaves out anyway |
| PHONEY012 | add `[FakeFor<T>]` to the class that already lists types, or create one |

The other rules need a decision a fix can't make, such as which value, seed or constructor to use. PHONEY012 is only a suggestion, since reflection is fine unless the app is trimmed or AOT compiled. The advisory rules (PHONEY004–008 and 010–014) are in the category `Phoney.Usage`, and the generator's (001–003 and 009) in `Phoney`, so you can tone down all advisory rules at once:

```ini
[*.cs]
dotnet_analyzer_diagnostic.category-Phoney.Usage.severity = suggestion
```

</details>

## Property checks

`Check` turns a generator into a property-based test: it generates objects, runs a property on each and, when one fails, **shrinks** it to the simplest object that still fails. Unlike classic property-based testing tools, the candidates are made by your generator, so the counterexample is realistic data that obeys your rules, annotations and conventions, with names, email and dates that still agree:

<!-- snippet: readme-check -->
```csharp
Fake.For<Customer>().CollectionSize(0, 6)
    .Check(c => c.Orders.Sum(o => o.Quantity * o.Price) < 5_000);          // returns false: fails

Fake.For<Order>().Check(o => Pricing.Total(o).ShouldBeGreaterThanOrEqualTo(0));   // any assertion library
await Fake.For<Order>().CheckAsync(async o => await Assert.That(await api.Quote(o)).IsPositive());
```
<!-- end snippet -->

```text
FakeCheckException<Customer>: The property failed for Customer number 1 of 100 (seed 286532772, shrunk in 63 steps).
Counterexample:
  Customer { Id = 1, FirstName = "Aaliyah", LastName = "Abbott", Email = "Aaliyah.Abbott0@gmail.com", BirthDate = 1944-01-02, Orders = [Order { Id = 1, Sku = "AAA-00000", Quantity = 13, Price = 384.69, CreatedAt = 2024-01-01T00:00:00.0000000+00:00 }] }
Because: the property returned false
Original:
  Customer { Id = 1, FirstName = "Eusebio", LastName = "Oberbrunner", …, Orders = [Order { …, Quantity = 81, Price = 600.90, … }, Order { … }, Order { … }] }
Replay: PHONEY_SEED=286532772 dotnet test, or Seed(286532772) on the generator.
```

- **Shrinking replays simpler draws**: every value Phoney makes comes from one stream of random numbers, so `Check` records the stream of the failing object and tries smaller streams (fewer and lower draws): collections lose elements, numbers move to their lowest value that still fails, texts and list values become the first ones (`"Aaliyah Abbott"`, `"AAA-00000"`). Each candidate goes through the generator again, so `With`, `[Range]`, `Unique`, `Where`, nested generators and both the reflection and the source-generated models apply as usual; a candidate the generator can't make is skipped.
- **The same bug**: shrinking keeps to the kind of failure it found (returning `false`, or the same exception type), so a simpler object that fails for another reason doesn't replace it. The exception the property threw for the counterexample is the `InnerException`.
- **Replayable**: the seed is the generator's `Seed(…)`, else `PHONEY_SEED`, else a new random one, and the report says how to replay it. The tested objects are those `Generate(count)` makes for that seed, and shrinking is deterministic, so the same seed finds and shrinks the same counterexample. Checking doesn't move the generator's own sequence.
- `FakeCheckException<T>` has `Counterexample`, `Original`, `Seed`, `Index`, `Tested` and `ShrinkSteps`. `Check(property, count: 1_000, maxShrinks: 5_000)` tests more objects and shrinks further; `maxShrinks: 0` reports the original object. `CheckAsync` takes a `CancellationToken`, and the synchronous `Check` refuses an `async` lambda (it would run as `async void`, pass before the property finished and crash the process on a later failure) and points to `CheckAsync`. A chain that ends in `Check` is analysed like one that ends in `Generate` (**PHONEY004**, **PHONEY010**, **PHONEY011**).

### Checking parameters

`Fake.Check` checks a lambda of up to four parameters. They are filled like `[FakeData]` fills test parameters (by name, type and data annotations, and the values of one row agree), and a failing row is shrunk the same way:

<!-- snippet: readme-check-parameters -->
```csharp
Fake.Check((OrderLine line, [Range(0, 1000)] int discount) => Pricing.Total(line, discount) >= 0);
Fake.Check((string email, [Range(18, 99)] int age) => Signup.Validate(email, age).ShouldBeEmpty());
await Fake.CheckAsync(async (Customer customer) => await api.Register(customer));
```
<!-- end snippet -->

```text
FakeCheckException<Object[]>: The property failed for row number 1 of 100 (seed 355719690, shrunk in 25 steps).
Counterexample:
  line = OrderLine { Sku = "AAA-00000", Quantity = 1, Price = 0.01 }, discount = 11
Because: the property returned false
Original:
  line = OrderLine { Sku = "BDH-75099", Quantity = 37, Price = 303.75 }, discount = 629
Replay: PHONEY_SEED=355719690 dotnet test.
```

- The seed is the facade's when it is seeded (`Fake.Seeded`, `[FakeSeed]`), else `PHONEY_SEED`, else a new random one. `Counterexample` and `Original` are the rows (`object?[]`), in parameter order.
- For more parameters, or to pin the seed in code, use the generator underneath: `Fake.Arguments(method).Seed(42).Check(row => …)` (also `Check(Action<object?[]>)` and `CheckAsync`).
- In a test framework, `[FakeCheck]` turns a test method into such a check: the test runs once per row and fails with the shrunk row. See [`[FakeCheck]`](#property-checks-in-test-methods).

### Stateful checks

Some bugs only show up after a particular sequence of calls. `Fake.Steps` runs random sequences of steps against a fresh state, checks the invariants after every step and, when one breaks, **shrinks the sequence** to the shortest one that still breaks it, with the simplest arguments:

<!-- snippet: readme-steps -->
```csharp
Fake.Steps(() => new BankAccount())
    .Step("deposit", f => f.Finance.Amount(1, 100), (a, amount) => a.Deposit(amount))
    .Step("withdraw", f => f.Finance.Amount(1, 100), (a, amount) => a.Withdraw(amount), when: a => a.Balance > 0)
    .Invariant(a => a.Balance >= 0)
    .Check();                                                   // fails: Withdraw allows an overdraft
```
<!-- end snippet -->

```text
FakeCheckException<StepRun<BankAccount>>: The property failed for run number 3 of 100 (seed 742876089, shrunk in 81 steps).
Counterexample:
  1. deposit 1
  2. withdraw 1.01
Because: the invariant a => a.Balance >= 0 failed after step 2
Original:
  1. deposit 67.64
  2. deposit 92.22
  3. withdraw 2.16
  …
  7. withdraw 91.2
Replay: PHONEY_SEED=742876089 dotnet test, or Seed(742876089) on the steps.
```

Model-based testing needs nothing extra: make the state a pair of the system and a simple model of it, and let the invariant compare the two. An argument can be an object of a generator, and it can be picked from the state:

<!-- snippet: readme-steps-model -->
```csharp
var lines = Fake.For<BasketLine>().WithOneOf(l => l.Sku, ["A-1", "B-2", "C-3"]);
Fake.Steps(() => (Basket: new Basket(), Model: new List<BasketLine>()))
    .Step("add", lines, (s, line) =>
    {
        s.Basket.Add(line);
        s.Model.Add(line);
    })
    .Step("remove", (f, s) => f.Random.Element(s.Model), (s, line) =>
    {
        s.Basket.Remove(line);
        s.Model.Remove(line);
    }, when: s => s.Model.Count > 0)
    .Invariant(s => s.Basket.Total == s.Model.Sum(l => l.Quantity * l.Price))
    .Check();
```
<!-- end snippet -->

```text
Counterexample:
  1. add BasketLine { Sku = "B-2", Quantity = 1, Price = 1.09 }
  2. add BasketLine { Sku = "B-2", Quantity = 1, Price = 1.09 }
Because: the invariant s => s.Basket.Total == s.Model.Sum(l => l.Quantity * l.Price) failed after step 2
```

- **Steps** take no argument, an argument from the faker (`f => …`), one from the faker and the state (`(f, s) => …`), or an object of an `ObjectGenerator<T>` with all its rules. The report shows each argument after the step's name. `when:` is a precondition: a step runs only while it holds, and a run ends when no step may run. A check in which no step could ever run (every `when:` false for the new state) fails instead of passing, and step names must differ, so the report says which step ran. An exception from a step fails the run, so assertions inside a step are postconditions.
- **Invariants** are a `bool` predicate or an assertion of any test framework (`Invariant(a => a.Balance.ShouldBeGreaterThanOrEqualTo(0))`). They are checked after the state is created and after every step, and the report names them as you wrote them.
- **Shrinking** works on the draws, as for `Check`: every step's draws lie together, so whole steps are deleted, and arguments become smaller, made by the same rules. Shrinking keeps to the kind of failure it found (an invariant that is false, or the same exception type).
- **Seeds**: `Seed(…)` (or the facade's, inside `Fake.Seeded` and `[FakeSeed]`), else `PHONEY_SEED`, else a new one. Run *n* depends only on the seed and *n*. `Locale(…)` and `ReferenceDate(…)` set up the faker, and dates are relative to `Faker.DefaultSeededReferenceDate`.
- `Check(runs: 100, maxSteps: 50, maxShrinks: 1000)` are the defaults. `CheckAsync` also runs `async` steps and invariants, one at a time, and `Check` refuses them. A state that is `IDisposable` or `IAsyncDisposable` is disposed after every run, and the factory must return a new state each time: one that returns the same object (`() => _account`) is refused, because its runs would share their history and no failure could be replayed. `FakeCheckException<StepRun<TState>>` has the runs as `Original` and `Counterexample`, each with its `Steps`, final `State` and `FailedAt`. The check is immutable like a generator, so a dropped `Step(…)` is **PHONEY005**, and constant bad counts are **PHONEY011**.

## Test data in xUnit, NUnit, MSTest and TUnit

`Phoney.Xunit` ([xUnit.net](https://xunit.net) v3), `Phoney.NUnit`, `Phoney.MSTest` and `Phoney.TUnit` ([TUnit](https://tunit.dev)) add `[FakeData]`, which fills test parameters the way Phoney fills the members of an object. They share their options, seeds and rules, so a test gets the same values whichever framework runs it.

```bash
dotnet add package Phoney.Xunit     # or Phoney.NUnit, Phoney.MSTest, Phoney.TUnit
```

```csharp
// xUnit.net v3
[Theory, FakeData]
public void Places_order(Customer customer, string email, [Range(1, 10)] int quantity) { … }

// NUnit: [FakeData] replaces [Test], like [TestCase]
[FakeData(Count = 5, Locale = "sv")] // five test cases with Swedish data
public void Formats_address(string street, string city, string zipCode) { … }

// MSTest
[TestMethod, FakeData]
public void Places_order(Customer customer, string email, [Range(1, 10)] int quantity) { … }

// TUnit
[Test, FakeData]
public async Task Places_order(Customer customer, string email, [Range(1, 10)] int quantity) { … }
```

- Parameters are filled by name and type, objects and collections recursively, data annotations are honoured, and the parameters of one test case agree like the members of one object: `firstName`, `email`, `birthDate` and `age` describe one person, `street`, `city` and `zipCode` one address.
- **Reproducible by default**: the seed is derived from the test's class, method and parameters, so every run and machine gets the same values and test names. Options: `Count`, `Seed`, `Locale`, `NullProbability` and `ReferenceDate`; options you don't set come from `Fake.Defaults` and `Fake.Locale`.
- **`PHONEY_SEED=123 dotnet test`** moves the seed of every `[FakeData]` test at once, to run the suite on other data; the same value replays it, and an explicit `Seed` stays as it is.
- Interface and abstract parameters get a subtype from `Fake.Subtypes` or `[JsonDerivedType]`. Test data is created while the framework discovers tests, so register conventions and subtypes before that: in a module initializer, or in TUnit a `[Before(TestDiscovery)]` hook.
- xUnit, NUnit and MSTest fill method parameters; TUnit also fills constructor parameters and `required` properties.
- Supported versions: **xUnit.net v3 3.0** and later (3.x and 4.x), **NUnit 4.0** and later (4.x and 5.x), **MSTest 4.0** and later (4.0 changed the data source interface, so 3.x is not supported) and **TUnit 1.10** and later.

### Property checks in test methods

`[FakeCheck]` (in all four packages) runs a test once for each of 100 generated rows of its parameters and, when it fails for one, shrinks the row and fails with the simplest one:

In TUnit:

<!-- snippet: tunit-fake-check -->
```csharp
[Test, FakeCheck]
public void Total_is_never_negative(Order order, [Range(0, 100)] int discount) =>
    Pricing.Total(order, discount).ShouldBeGreaterThanOrEqualTo(0);
```
<!-- end snippet -->

In xUnit.net v3, NUnit and MSTest, `[FakeCheck]` replaces `[Fact]`, `[Test]` or `[TestMethod]`. When the property fails for a row:

```text
FakeCheckException<Object[]>: The property failed for row number 12 of 100 (seed 812734, shrunk in 31 steps).
Counterexample:
  order = Order { Lines = [OrderLine { Sku = "AAA-00000", Quantity = 1, Price = 0.01 }], … }, discount = 2
…
Replay: PHONEY_SEED=812734 dotnet test, or [FakeCheck(Seed = 812734)].
```

- Parameters are filled like `[FakeData]` fills them, but the rows are **new on every run**, so the suite explores more data over time; `[FakeCheck(Seed = 812734)]` or `PHONEY_SEED` replays a failure and its shrinking exactly.
- Options: `Count` (default 100), `MaxShrinks` (default 1000, 0 reports the original row), `Seed`, `Locale`, `NullProbability` and `ReferenceDate`.
- The framework lists one test and reports one result; the failure message names the failing row. Every exception a row throws fails it, so use the framework's assertions as usual (in NUnit, `Assert.Pass()` passes a row).
- **Around each row**: TUnit and xUnit.net run the rows on one instance of the test class (TUnit inside the executor the test already has, `[TestExecutor<T>]`); NUnit runs them between one `[SetUp]` and `[TearDown]`; MSTest invokes each row as a full test (a new instance, `[TestInitialize]` and `[TestCleanup]`). `[FakeSeed]` wraps the whole check in every framework (in MSTest through `[FakeSeedClass]`).
- The options of the framework's own attribute apply to the whole check: `Skip`, `Timeout`, `DisplayName` and `Explicit` in xUnit.net, `DisplayName` in MSTest, NUnit attributes such as `[Timeout]` and `[Category]`.

### Replayable random data

Run a test on random data and, **when it fails, get the seed that replays it**. Every test package has a `[FakeSeed]` attribute: it seeds the `Fake` facade around the test and prints the seed in the test output when the test fails.

In TUnit:

<!-- snippet: tunit-fake-seed -->
```csharp
[Test, FakeSeed]
public void Totals_add_up()
{
    var orders = Fake.Many<Order>(100);   // new orders on every run, the same ones when replayed

    orders.Sum(o => o.Total).ShouldBe(orders.SelectMany(o => o.Lines).Sum(l => l.Quantity * l.Price));
}
```
<!-- end snippet -->

In xUnit.net v3 it is `[Fact, FakeSeed]` (also on `[Theory]` and `[FakeCheck]`), in NUnit `[Test, FakeSeed]` (also on `[TestCase]` and `[FakeCheck]`), and in MSTest `[FakeSeed]` instead of `[TestMethod]` or `[FakeSeedClass]` instead of `[TestClass]`. When the test fails, its output says:

```text
Phoney: this test ran with random seed 481516234. Replay it with [FakeSeed(481516234)] or PHONEY_SEED=481516234.
```

- **Replay** one test with `[FakeSeed(481516234)]`, or a whole run with `PHONEY_SEED=481516234 dotnet test`. A pinned seed wins over `PHONEY_SEED`, and a `PHONEY_SEED` that isn't a whole number is reported.
- Only the `Fake` facade of the test is seeded, not generators created earlier (a `static` field) or with their own `.Seed(...)`. Parallel tests don't affect each other, and every row of a theory, test case or data row starts from the seed.
- **Where it goes**: on a method, a class or the assembly (`[assembly: FakeSeed]`) in TUnit, xUnit.net and NUnit; the method wins over the class and the class over the assembly, and only the one that wins reports. MSTest has no hook next to `[TestMethod]`, so `[FakeSeed]` takes its place on a method, and `[FakeSeedClass]` takes the place of `[TestClass]` to seed every test of a class (`[DataRow]` and `[FakeCheck]` tests too; a method's own `[FakeSeed]` wins).
- **Set-up code**: MSTest runs `[TestInitialize]` and `[TestCleanup]` inside the seed; NUnit does for `[FakeSeed]` on a class or the assembly; TUnit and xUnit.net seed the test body. TUnit's attribute also wraps the executor a test already has (`[TestExecutor<T>]`).
- Only failures print: skipped, ignored and inconclusive tests don't.
- **Without an attribute**, `FakeSeed.Run(() => { … }, sink)` (or `RunAsync`) does the same around a body and reports every exception to your sink (`FakeSeed.Run(..., seed: n)` replays it). For another test framework, open a run with `FakeSeed.Begin(seed, "[MySeed({0})]")` where the test starts and end it with `FakeSeedRun.Current?.End(failed, output.WriteLine)` where it ends; runs nest the same way.
- Other frameworks can build on the same machinery with `Fake.Arguments(method)`, which returns rows of values for a parameter list.

## Dependency injection and ASP.NET Core

The `Phoney.DependencyInjection` package registers fakers and generators in `IServiceCollection`:

<!-- snippet: di-add-phoney -->
```csharp
builder.Services.AddPhoney(o =>
    {
        o.Locale = "sv";
        o.Seed = 42;                                            // every scope starts at the same seed
    })
    .AddGenerator<Customer>(g => g.With(c => c.Country, "SE"))  // a singleton ObjectGenerator<Customer>
    .AddGenerator(TestData.Order);                              // a [FakeFor<Order>] generator: no reflection, AOT safe
```
<!-- end snippet -->

and use them in endpoints, controllers or services:

<!-- snippet: di-minimal-api -->
```csharp
app.MapGet("/demo/customers", (ObjectGenerator<Customer> customers) => customers.Generate(10));
app.MapGet("/demo/name", (IFaker faker) => faker.Person.FullName());
```
<!-- end snippet -->

- `IFaker`/`Faker` are scoped, `IFakerFactory` creates fakers for other locales and seeds, and generators are singletons. `IFaker` itself is in the core package, for your own abstractions and test doubles.
- `PhoneyOptions`: `Locale`, `Seed` (every scope starts at the seed, so each request or test scope is reproducible), `ReferenceDate` and `TimeProvider` (also taken from the container, such as a `FakeTimeProvider`).
- In integration tests, call `AddPhoney(o => o.Seed = 1)` again in `WebApplicationFactory.ConfigureTestServices`; it configures the same options.

## EF Core seeding

The `Phoney.EntityFrameworkCore` package turns generated data into `HasData` seed data:

<!-- snippet: ef-has-fake-data -->
```csharp
protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    modelBuilder.Entity<Customer>().Property(c => c.Email).HasMaxLength(100);

    var customers = modelBuilder.Entity<Customer>().HasFakeData(50);
    modelBuilder.Entity<Order>().HasFakeData(200, g => g.With(o => o.Status, OrderStatus.Paid));
    modelBuilder.Entity<Review>().HasFakeData(20, g => g.WithOneOf(r => r.CustomerId, customers, c => c.Id));
}
```
<!-- end snippet -->

- The data is the same on every model build (the seed is derived from the entity name), so migrations stay stable.
- Navigations and owned objects are left empty, strings respect `HasMaxLength`, a single integer key is numbered 1…n when values clash, and foreign keys point at seeded principals (seed principals first, or link with `WithOneOf`; a key to the same table points at an earlier row).
- Call it after the entity's other configuration, since it reads keys, maximum lengths and navigations from the model.

## NodaTime

The `Phoney.NodaTime` package adds NodaTime values and members:

<!-- snippet: readme-noda -->
```csharp
Instant created = faker.Noda().Instant.Past();
LocalDate birthday = faker.Noda().LocalDate.Birthdate();
Interval stay = faker.Noda().Interval();         // also DateInterval, YearMonth, AnnualDate, Offset
var subscriptions = Fake.Many<Subscription>(10); // Instant CreatedAt, LocalDate BirthDate… follow the conventions
```
<!-- end snippet -->

`Instant`, `OffsetDateTime`, `ZonedDateTime`, `LocalDateTime`, `LocalDate`, `LocalTime` and `Duration` members are generated like their built-in counterparts, so `CreatedAt`, `ExpiresAt`, `BirthDate` and `Age` agree, with reflection and with source-generated models. See the [package README](https://github.com/Quattordici/Phoney/blob/main/src/Phoney.NodaTime/README.md).

## WireMock.Net mocks

The `Phoney.WireMock` package answers WireMock.Net requests with fake JSON that belongs to the URL:

<!-- snippet: wiremock-customers -->
```csharp
var server = WireMockServer.Start();

server.Given(Request.Create().WithPath("/customers/*").UsingGet())
      .RespondWith(Response.Create().WithFakeJson(Fake.For<Customer>()));            // /customers/42 is always the same customer

server.Given(Request.Create().WithPath("/customers").UsingGet())
      .RespondWith(Response.Create().WithFakeJsonList(Fake.For<Customer>(), 5, 20)); // a stable 5 to 20 per URL
```
<!-- end snippet -->

Nothing is stored: each body is `GenerateFor` of the request's key (the path and query by default, or your own, such as the id), so your assertions can compute the expected object. Rules and seeds apply, and a `JsonTypeInfo<T>` overload keeps it reflection free. See the [package README](https://github.com/Quattordici/Phoney/blob/main/src/Phoney.WireMock/README.md).

## Performance

Locale data is compiled ahead of time into compact Brotli-compressed resources (about 1 MB for all locales) and loaded lazily: opening a locale only indexes it, and each entry is decoded the first time it is read. Fallback chains are resolved once into a flat array, so a lookup is one array index and picking a name returns a stored string without allocating. Templates are parsed once and cached.

Indicative numbers (Intel Xeon 2.1 GHz with 4 cores, Linux, .NET 10.0.13, BenchmarkDotNet short run):

| Operation | Time | Allocated |
|---|---:|---:|
| `SeededRandom.Int(0, 1000)` | 1.0 ns | 0 B |
| `Person.FirstName()` | 4.8 ns | 0 B |
| `Helpers.FromRegExp("[A-Z]{3}-\\d{4}")` | 90 ns | 144 B |
| `Person.FullName()` | 138 ns | 57 B |
| `Parse("{{person.firstName}} {{person.lastName}} lives in {{location.city}}")` | 228 ns | 98 B |
| `Finance.Iban()` | 457 ns | 388 B |
| 1,000 customers with address and 1–3 orders | 1.9 ms | 1.3 MB |
| … with `GenerateParallel` | 0.75 ms | 1.3 MB |
| Opening the `en` locale (once per process) | 2.7 ms | 780 KB |

```bash
dotnet run -c Release --project benchmarks/Phoney.Benchmarks -- --filter '*'
```

### Compared with other libraries

The same scenarios against the best-known .NET libraries, every one seeded: [Bogus](https://github.com/bchavez/Bogus) 35.6.5, [AutoBogus](https://github.com/nickdodd79/AutoBogus) 2.13.1, [AutoFixture](https://github.com/AutoFixture/AutoFixture) 4.18.1, [NBuilder](https://github.com/nbuilder/nbuilder) 6.1.0 and [Faker.Net](https://github.com/slowmonkey/Faker.NET) 2.0.163. Each cell is the mean time and the memory allocated per operation (BenchmarkDotNet 0.15.8, 15 iterations after 5 warm-up iterations, .NET 10.0.13, Intel Xeon 2.1 GHz with 4 cores, Linux). The fastest time in each row is bold, and "–" means the library has no such feature.

| Scenario | Phoney | Phoney (reflection) | Bogus | AutoBogus | AutoFixture | NBuilder | Faker.Net |
|---|---:|---:|---:|---:|---:|---:|---:|
| First name | **5.0 ns / 0 B** | – | 87.0 ns / 37 B | – | – | – | 58.4 µs / 139 KB |
| Full name | **137 ns / 57 B** | – | 207 ns / 127 B | – | – | – | 84.4 µs / 194 KB |
| Email | **176 ns / 73 B** | – | 1.56 µs / 1.5 KB | – | – | – | 91.2 µs / 196 KB |
| Street address | **159 ns / 61 B** | – | 2.92 µs / 4.4 KB | – | – | – | 67.7 µs / 91 KB |
| Sentence | **303 ns / 481 B** | – | 890 ns / 847 B | – | – | – | 45.0 µs / 77 KB |
| Flat objects (×1,000) | 1.41 ms / 731 KB | **1.38 ms / 833 KB** | 10.7 ms / 8.9 MB | 366 ms / 648 MB | 85.4 ms / 49 MB | 3.59 ms / 3.8 MB | – |
| Object graphs (×1,000) | 5.80 ms / 5.4 MB | **5.55 ms / 5.4 MB** | 18.2 ms / 14 MB | 2.02 s / 3.32 GB | 318 ms / 204 MB | 25.0 ms / 19 MB | – |
| **Data it makes** | realistic, and the parts of an object agree (the email matches the name) | same | realistic, with a rule written by hand for every member | random unrelated words and numbers | the member name and a GUID | the member name and a counter | realistic values, but every call is independent |

"Phoney" is the source-generated model (`[FakeFor<T>]`) and "Phoney (reflection)" the reflection model; the value rows have one column because they don't involve a model. A flat object has 11 members; a graph is a customer with an address and two purchases of two lines each, plus an enum.

- **The libraries don't produce the same data.** Only Phoney and Bogus make realistic values that agree with each other, and Bogus needs a rule written by hand for every member (the nested `Faker<T>`s composed by hand), where Phoney gets the same shape from name conventions. Run `check` (below) to see what each library makes.
- **NBuilder has no object-graph support**, so its graph is composed by hand with `.All().Do(...)`. **Faker.Net only offers single values**, one static call each, which is why it has no object rows.

<details>
<summary>Native AOT and start-up</summary>

The same scenarios built and run with Native AOT (ILCompiler of .NET 10.0.13, instruction set x86-64-v3). Before a library is timed, a check makes sure it really makes what is timed: "fails" means it throws, or for a graph makes incomplete objects. The reflection model of Phoney isn't available with Native AOT (it is marked `RequiresDynamicCode`).

| Scenario | Phoney | Phoney (reflection) | Bogus | AutoBogus | AutoFixture | NBuilder | Faker.Net |
|---|---:|---:|---:|---:|---:|---:|---:|
| First name | **13.1 ns / 0 B** | – | 100 ns / 37 B | – | – | – | 57.4 µs / 139 KB |
| Full name | **184 ns / 57 B** | – | 241 ns / 127 B | – | – | – | 85.4 µs / 193 KB |
| Email | **229 ns / 73 B** | – | 1.87 µs / 1.5 KB | – | – | – | 92.1 µs / 196 KB |
| Street address | **190 ns / 61 B** | – | 5.79 µs / 4.7 KB | – | – | – | 50.6 µs / 92 KB |
| Sentence | **283 ns / 481 B** | – | 1.25 µs / 831 B | – | – | – | 43.8 µs / 77 KB |
| Flat objects (×1,000) | **1.67 ms / 731 KB** | fails | fails | 1.01 s / 864 MB | 396 ms / 130 MB | 9.76 ms / 8.8 MB | – |
| Object graphs (×1,000) | **6.16 ms / 5.4 MB** | fails | fails | fails | fails | 38.2 ms / 28 MB | – |

Bogus works with Native AOT for single values but not for objects (it builds its property setters with `MakeGenericMethod`, which has no native code). AutoBogus works for flat objects but not for graphs, and AutoFixture makes graphs without their collections. Phoney's source-generated model makes the same data as with the JIT, for the same seed.

**Start-up**: the time from `Main` to the first generated object of a fresh process (median of 15 processes). "JIT" is a plain `dotnet` run, "ReadyToRun" the app published with `-p:PublishReadyToRun=true`, and "Native AOT" the app published with Native AOT:

| Library | JIT | ReadyToRun | Native AOT |
|---|---:|---:|---:|
| Phoney (reflection) | 127 ms | 71 ms | fails |
| Phoney (source generated) | 86 ms | 40 ms | 4.8 ms |
| Bogus | 121 ms | 83 ms | fails |
| AutoBogus | 95 ms | 67 ms | 19 ms |
| AutoFixture | 53 ms | 36 ms | 2.1 ms |
| NBuilder | 19 ms | 17 ms | 0.6 ms |
| Faker.Net | 14 ms | 14 ms | 3.1 ms |

Most of Phoney's first call is JIT compilation of its own code, paid once per process, so it matters for short-lived tools and not for services or test runs. The Phoney package therefore also carries `Phoney.dll` precompiled with ReadyToRun for `win-x64`, `linux-x64`, `linux-arm64` and `osx-arm64` (under `runtimes/<rid>/lib/<tfm>`). The .NET host picks the copy for its platform by itself, also without a runtime identifier, so the first object comes about twice as fast with no setting. It is the same IL, so the data is identical, and Native AOT and trimming compile from the IL.

Reproduce the tables with:

```bash
dotnet run -c Release --project benchmarks/Phoney.Benchmarks.Comparison -- --filter '*' --artifacts out   # the timed matrix
dotnet run -c Release --project benchmarks/Phoney.Benchmarks.Comparison -- summarize out                   # prints it as a markdown table
PHONEY_BENCH_AOT=1 dotnet run -c Release --project benchmarks/Phoney.Benchmarks.Comparison -- --filter '*' --artifacts out-aot   # the same with Native AOT
dotnet run -c Release --project benchmarks/Phoney.Benchmarks.Comparison -- cold                           # start-up, one process per measurement
dotnet publish benchmarks/Phoney.Benchmarks.Comparison -c Release -r linux-x64 -p:PublishReadyToRun=true -o out-r2r-app   # the app with ReadyToRun:
out-r2r-app/Phoney.Benchmarks.Comparison cold                                                              # its start-up
dotnet publish benchmarks/Phoney.Benchmarks.Comparison -c Release -r linux-x64 -p:AotComparison=true -o out-aot-app   # the app with Native AOT:
out-aot-app/Phoney.Benchmarks.Comparison cold                                                              # its start-up
out-aot-app/Phoney.Benchmarks.Comparison sanity                                                            # 1,000 objects per library: how many differ, how many are incomplete
dotnet run -c Release --project benchmarks/Phoney.Benchmarks.Comparison -- cold-phases                    # where Phoney's first call spends its time (and JIT time)
dotnet run -c Release --project benchmarks/Phoney.Benchmarks.Comparison -- check                          # what each library actually produces
```

</details>

## How the faker.js data gets in

```
@faker-js/faker (npm, pinned)  →  tools/extract (Node)      →  data/raw/*.json
data/raw/*.json                →  tools/Phoney.DataCompiler  →  src/Phoney/Resources/Locales/*.bin.br
                                                               src/Phoney/Data/Generated/*.g.cs
                                                               data/report.md
```

The compiler flattens faker.js definitions into typed entries, builds a key catalog (so modules use integer keys), and **validates every template** against faker.js' method list and each locale's fallback chain; broken references fail the build. The **Sync faker.js data** workflow runs weekly: when npm has a newer `@faker-js/faker` it re-imports, recompiles and tests, then opens a pull request with the data diff and report, or an issue if the new data needs code changes. To update manually:

```bash
cd tools/extract && npm install --save-exact @faker-js/faker@latest && node export-locales.mjs ../../data/raw && cd ../..
dotnet run --project tools/Phoney.DataCompiler
dotnet test
```

## Building and contributing

```bash
dotnet build
dotnet test
dotnet publish tests/Phoney.AotSmoke -c Release   # Native AOT smoke test
```

Issues and pull requests are welcome; [CONTRIBUTING.md](https://github.com/Quattordici/Phoney/blob/main/CONTRIBUTING.md) explains how to propose a change and what CI checks, and [SECURITY.md](https://github.com/Quattordici/Phoney/blob/main/SECURITY.md) how to report a vulnerability.

## License

[MIT](https://github.com/Quattordici/Phoney/blob/main/LICENSE). Locale data and parts of the generation logic come from [faker.js](https://github.com/faker-js/faker) (MIT); see [THIRD-PARTY-NOTICES.md](https://github.com/Quattordici/Phoney/blob/main/THIRD-PARTY-NOTICES.md).
