using Microsoft.Extensions.DependencyInjection;
using Phoney;
using Phoney.AotSmoke;
using Phoney.Generation;
using Phoney.NodaTime;

// Exercises the AOT-relevant paths and exits non-zero on failure.
var faker = new Faker("sv", seed: 42);
Check(faker.Person.FullName(), "person");
Check(faker.Internet.Email(), "email");
Check(faker.Location.StreetAddress(useFullAddress: true), "address");
Check(faker.Finance.Iban("SE"), "iban");
Check(faker.Parse("{{person.firstName}} från {{location.city}}"), "template");
Check(faker.Helpers.FromRegExp("[A-Z]{3}-\\d{3}"), "regex");
Check(faker.Internet.Jwt(), "jwt");

foreach (var locale in Locales.All)
{
    if (locale.Code != "base")
        Check(new Faker(locale.Code, seed: 1).Person.FullName(), $"name in {locale.Code}");
}

var people = Fakes.Person.Seed(1).Locale("de").Generate(1_000);
Check(people[0].Email, "generated person");
Check(people[0].Home.City, "nested address");
if (people.Any(p => p.Pets.Count == 0))
    throw new InvalidOperationException("collections were not populated");

var parallel = Fakes.Person.Seed(1).Locale("de").GenerateParallel(1_000);
if (!parallel.Select(p => p.Email).SequenceEqual(people.Select(p => p.Email)))
    throw new InvalidOperationException("parallel generation differs from sequential generation");

// A random count, and files written from the generated model: no reflection.
var ranged = Fakes.Person.Seed(4).Generate(2, 4);
if (ranged.Count is < 2 or > 4)
    throw new InvalidOperationException("random count outside its range");
var csv = Fakes.Person.Seed(4).ToCsv(5);
if (DataFeed.FromCsv(csv).Count != 5)
    throw new InvalidOperationException("CSV export did not read back");
if (!Fakes.Person.Seed(4).ToJson(3, indented: false).StartsWith("[{", StringComparison.Ordinal))
    throw new InvalidOperationException("JSON export is not an array of objects");

// Populating an existing object keeps what is set, also through the init-only members of a record.
var partial = Fakes.Person.Seed(2).Locale("sv").Populate(new Person { FirstName = "Anna", Home = new Address("Storgatan 1", "", "", "") });
if (partial.FirstName != "Anna" || partial.Home.Street != "Storgatan 1")
    throw new InvalidOperationException("populate overwrote existing values");
Check(partial.LastName, "populated last name");
Check(partial.Home.City, "populated nested record");
if (partial.Pets.Count == 0)
    throw new InvalidOperationException("populate did not fill collections");

// The facade without reflection: seeded like Fake.For, populates what is unset.
using (Fake.Seeded(9))
{
    var viaFacade = Fake.ForGenerated<Person>().Populate(new Person { FirstName = "Kim" });
    if (viaFacade.FirstName != "Kim")
        throw new InvalidOperationException("Fake.ForGenerated overwrote existing values");
    Check(viaFacade.LastName, "facade last name");
}

// Interfaces: [JsonDerivedType] defaults, [FakeSubtype] registrations and generator subtypes, no reflection.
var owners = Fakes.Person.Seed(3).Subtype<IContact, Email, Phone>().Generate(50);
if (owners.Any(p => p.Vehicle is not (Car or Bike)) || owners.Any(p => p.Insurance is not Policy) || owners.Any(p => p.Contact is not (Email or Phone)))
    throw new InvalidOperationException("subtypes were not generated");
if (!owners.Any(p => p.Contact is Email) || !owners.Any(p => p.Contact is Phone))
    throw new InvalidOperationException("one of several subtypes was not picked");

// Type-wide generators: every Address, Pet and IContact in the graph comes from the registered generator, no reflection.
var oslo = Fakes.Person.Seed(5)
    .WithGeneratorFor(Fake.ForGenerated<Address>().With(a => a.City, "Oslo"))
    .WithGeneratorFor<IContact, Email>(Fake.ForGenerated<Email>().With(e => e.Address, "oslo@example.com"))
    .Generate(20);
if (oslo.Any(p => p.Home.City != "Oslo") || oslo.Any(p => p.Contact is not Email { Address: "oslo@example.com" }))
    throw new InvalidOperationException("type generators were not used");

// A type configured once app-wide reaches the facade and nested objects, no reflection.
Fake.Generators.Configure<Address>(g => g.With(a => a.City, "Bergen"));
if (Fake.ForGenerated<Address>().Generate().City != "Bergen" || Fakes.Person.Seed(5).Generate().Home.City != "Bergen")
    throw new InvalidOperationException("the configured generator was not used");
Fake.Generators.Clear();

// A keyed scope keys the facade's generators: an object is the key's GenerateFor stand-in, no reflection.
var standIn = Fake.ForGenerated<Address>().GenerateFor("customer:42");
using (Fake.ForKey("customer:42"))
{
    if (Fake.ForGenerated<Address>().Generate() != standIn || Fake.ForGenerated<Address>().Generate() != standIn)
        throw new InvalidOperationException("the keyed scope did not give the key's stand-in");
}

// A seeded test run, as the [FakeSeed] attributes open one, reports how to replay a failure.
string? replay = null;
using (var run = FakeSeed.Begin(11, "[FakeSeed({0})]"))
{
    if (Fake.Person.FirstName() != new Faker(Fake.Locale, 11).Person.FirstName())
        throw new InvalidOperationException("the seeded run did not seed the facade");
    FakeSeedRun.Current?.End(failed: true, line => replay = line);
}
if (replay != "Phoney: this test ran with the pinned seed 11." || FakeSeedRun.Current is not null || Fake.IsSeeded)
    throw new InvalidOperationException("the seeded run did not report or end: " + replay);

// Invalid and boundary data from data annotations, through a generated model, no reflection.
var invalid = Fakes.Ticket.Seed(6).InvalidCases();
if (invalid.Count != 5 || !invalid.All(c => c.Member switch
    {
        "Seats" => c.Value.Seats is 0 or 9,
        "Code" => c.Value.Code.Length is 1 or 7,
        "Contact" => !c.Value.Contact.Contains('@'),
        _ => false,
    }))
{
    throw new InvalidOperationException("invalid cases were not invalid: " + string.Join("; ", invalid));
}

var edges = Fakes.Ticket.Seed(6).BoundaryCases();
if (!edges.Where(c => c.Member == "Seats").Select(c => c.Value.Seats).Order().SequenceEqual([1, 8]) || !edges.Where(c => c.Member == "Code").Select(c => c.Value.Code.Length).Order().SequenceEqual([2, 6]))
    throw new InvalidOperationException("boundary cases were wrong: " + string.Join("; ", edges));

// [Compare], [EnumDataType], [FileExtensions], [DataType] and an annotation built on [RegularExpression], through a generated model, no reflection.
var signups = Fakes.Signup.Seed(5).Generate(20);
if (signups.Any(s => s.ConfirmPassword != s.Password || s.Tier is not ("Free" or "Pro") || !s.Resume.EndsWith(".pdf", StringComparison.Ordinal)
    || !s.Contact.Contains('@') || s.Sku.Length != 8 || s.Sku[3] != '-'))
{
    throw new InvalidOperationException("annotations were not honoured: " + string.Join("; ", signups.Select(s => $"{s.ConfirmPassword}/{s.Password} {s.Tier} {s.Resume} {s.Contact} {s.Sku}")));
}

// Rules for members of nested objects (paths through objects and collections), through generated models, no reflection.
var oslo2 = Fakes.Person.Seed(7)
    .With(p => p.Home.City, "Oslo")
    .With(p => p.Pets.Each().PetName, "Rex")
    .Generate(20);
if (oslo2.Any(p => p.Home.City != "Oslo") || oslo2.SelectMany(p => p.Pets).Any(x => x.PetName != "Rex") || !oslo2.SelectMany(p => p.Pets).Any())
    throw new InvalidOperationException("path rules were not applied");

// Conditions and rule verification, through generated models, no reflection.
var threePets = Fakes.Person.Seed(8).Where(p => p.Pets.Count == 3).Generate(20);
if (threePets.Any(p => p.Pets.Count != 3))
    throw new InvalidOperationException("Where did not filter");
Fakes.Person.Seed(9).With(p => p.Home.City, "Oslo").Subtype<IContact, Email>().WithGeneratorFor(Fake.ForGenerated<Pet>()).VerifyRules().Generate(10);
try
{
    Fakes.Person.Seed(9).WithGeneratorFor(Fake.ForGenerated<Ticket>()).VerifyRules().Generate(10); // nothing in a Person needs a Ticket
    throw new InvalidOperationException("VerifyRules did not report an unused rule");
}
catch (InvalidOperationException e) when (e.Message.Contains("WithGeneratorFor<Ticket>", StringComparison.Ordinal))
{
}

if (Fakes.Person.Seed(10).Where(p => p.Pets, pets => pets.Count == 2).Generate(10).Any(p => p.Pets.Count != 2))
    throw new InvalidOperationException("Where on a member was not applied");

var numbered = Fakes.Person.Seed(10).Sequence(p => p.FirstName, i => "P" + i).Cycle(p => p.Status, [Status.Active, Status.Suspended]).Generate(6);
if (!numbered.Select(p => p.FirstName).SequenceEqual(["P0", "P1", "P2", "P3", "P4", "P5"]) || numbered[3].Status != Status.Suspended)
    throw new InvalidOperationException("Sequence or Cycle was not applied");

if (people.Any(p => p.Badges.Count == 0))
    throw new InvalidOperationException("read-only collections were not filled");
if (people.Any(p => p.Aliases.IsDefault || p.Aliases.Length == 0 || p.Visits.Count == 0))
    throw new InvalidOperationException("immutable or frozen collections were not generated");

// Data feeds (CSV and JSON) through generated models, no reflection.
var fed = Fakes.Person.Seed(12).WithFeed(DataFeed.FromCsv("FirstName,Status\nAnn,Suspended\n\"Bo, Jr.\",Active\n")).Generate(4);
var fedFromJson = Fakes.Person.Seed(12).WithFeed(DataFeed.FromJson("[{\"firstName\":\"Cy\",\"status\":\"suspended\"}]")).Generate(2);
if (!fed.Select(p => p.FirstName).SequenceEqual(["Ann", "Bo, Jr.", "Ann", "Bo, Jr."]) || fed[0].Status != Status.Suspended || fed[1].Status != Status.Active
    || fedFromJson.Any(p => p.FirstName != "Cy" || p.Status != Status.Suspended))
{
    throw new InvalidOperationException("feeds were not applied");
}

// Back-references through generated models, no reflection.
var folders = Fakes.Folder.Seed(11).WithBackReferences().Generate(5);
if (folders.Any(f => f.Documents.Count == 0 || f.Documents.Any(d => !ReferenceEquals(d.Folder, f))))
    throw new InvalidOperationException("back-references were not set");

// Rules for every member of a type, through generated models, no reflection.
if (Fakes.Person.Seed(10).WithEveryMemberOfType(Status.Suspended).Generate(10).Any(p => p.Status != Status.Suspended))
    throw new InvalidOperationException("WithEveryMemberOfType was not applied");

// Time: a TimeProvider drives relative dates.
var clock = new FixedTimeProvider(new DateTimeOffset(2040, 1, 1, 0, 0, 0, TimeSpan.Zero));
if (Fakes.Person.Seed(1).TimeProvider(clock).Generate().BirthDate.Year < 1950)
    throw new InvalidOperationException("time provider was not used");

// NodaTime: values and convention-driven members, no reflection.
if (faker.Noda().Instant.Past() >= NodaTime.Instant.FromDateTimeOffset(faker.ReferenceDate) || faker.Noda().TimeZone() is null)
    throw new InvalidOperationException("NodaTime values failed");
if (people.Any(p => p.CreatedAt == default || p.CreatedAt > NodaTime.Instant.FromDateTimeOffset(Faker.DefaultSeededReferenceDate)))
    throw new InvalidOperationException("NodaTime members were not generated");

// Dependency injection with a source-generated generator.
using (var services = new ServiceCollection().AddPhoney(o => o.Seed = 1).AddGenerator(Fakes.Person).Services.BuildServiceProvider())
{
    using var scope = services.CreateScope();
    Check(scope.ServiceProvider.GetRequiredService<IFaker>().Person.FullName(), "injected faker");
    if (scope.ServiceProvider.GetRequiredService<ObjectGenerator<Person>>().Generate().Email != Fakes.Person.Seed(1).Generate().Email)
        throw new InvalidOperationException("injected generator differs");
}

// National ids: valid check digits, no reflection.
var personnummer = faker.NationalId.Person();
if (!NationalIds.IsValid(NationalIdKind.Person, "SE", personnummer))
    throw new InvalidOperationException($"invalid personnummer '{personnummer}'");
Check(faker.NationalId.Vat("GB"), "vat number");

// Closed generic classes, tuples, memory, grids, addresses and big numbers as members of a generated model.
var shipment = ShipmentFakes.Shipment.Seed(5).Generate();
Check(shipment.Reply.Payload.Name, "generic member");
Check(shipment.Reply.Items.Count > 0 ? shipment.Reply.Items[0].Name : null, "generic member items");
Check(shipment.Pair.Item2, "tuple");
Check(shipment.Entry.Key, "key/value pair");
Check(shipment.Address.ToString(), "IP address");
Check(shipment.Version.ToString(), "version");
Check(shipment.Weight.ToString(), "big number");
if (shipment.Buffer.Length == 0 || shipment.Grid.Length == 0 || shipment.Pair.Item1 == 0)
    throw new InvalidOperationException("buffer, grid or tuple not filled");

// A random subset per object, for a list member: no reflection, positions in stack memory.
var roles = new[] { "admin", "editor", "viewer", "billing", "support" };
var crew = ShipmentFakes.Shipment.Seed(12).WithSubsetOf(s => s.Crew, roles, (2, 3)).Generate(100);
if (crew.Any(s => s.Crew.Count is < 2 or > 3 || s.Crew.Distinct().Count() != s.Crew.Count))
    throw new InvalidOperationException("subset off");

// A weighted subset: the heavy value is almost always in it, taken one at a time by weight, without reflection.
string[] rarities = ["common", "rare", "unique"];
double[] rarityWeights = [1000.0, 5.0, 1.0];
var weightedCrew = ShipmentFakes.Shipment.Seed(13).WithSubsetOf(s => s.Crew, rarities, rarityWeights, 2).Generate(200);
if (weightedCrew.Any(s => s.Crew.Count != 2 || s.Crew.Distinct().Count() != 2) || weightedCrew.Count(s => s.Crew.Contains("common")) < 190)
    throw new InvalidOperationException("weighted subset off");

// A member view: the list subset goes through a Convert node to the IEnumerable<T> overload, and Normal through generic math, without reflection.
var viewed = ShipmentFakes.Shipment.Seed(12).Member(s => s.Crew, m => m.SubsetOf(roles, (2, 3))).Generate(100);
var viewedWeights = ShipmentFakes.Shipment.Seed(9).Member(s => s.Weight, m => m.Normal(1000, 50).Where(w => w > 0)).Generate(50);
if (!viewed.Select(s => string.Join(",", s.Crew)).SequenceEqual(crew.Select(s => string.Join(",", s.Crew))) || viewedWeights.Any(s => s.Weight <= 0))
    throw new InvalidOperationException("member view off");

// Weighted choices: the running totals are made once and a pick allocates nothing.
var picked = ShipmentFakes.Shipment.Seed(11).WithOneOf(s => s.Weight, (new System.Numerics.BigInteger(5), 9), (new System.Numerics.BigInteger(7), 1)).Generate(400);
if (picked.Any(s => s.Weight != 5 && s.Weight != 7) || picked.Count(s => s.Weight == 5) < 320)
    throw new InvalidOperationException("weighted choice off");

// Normally distributed numbers: generic math over a BigInteger and a nullable, in a generated model, without reflection.
var heavy = ShipmentFakes.Shipment.Seed(9).WithNormalDistribution(s => s.Weight, 1000, 50).Generate(200);
var average = heavy.Average(s => (double)s.Weight);
if (average is < 980 or > 1020)
    throw new InvalidOperationException($"normal distribution off: {average}");
Check(faker.Number.Normal<decimal>(100, 15, min: 50, max: 150).ToString(System.Globalization.CultureInfo.InvariantCulture), "normal decimal");

// A property check shrinks through the generated model and describes the counterexample without reflection.
try
{
    Fakes.Person.Seed(14).Check(p => p.Pets.Count < 2);
    throw new InvalidOperationException("the property check passed");
}
catch (FakeCheckException<Person> failure) when (failure.Counterexample.Pets.Count == 2 && failure.Message.Contains("Pets = [", StringComparison.Ordinal))
{
    Check(failure.Counterexample.Email, "shrunk counterexample");
}

// A stateful check makes step arguments through the generated model and shrinks the sequence of steps.
try
{
    Fake.Steps(() => new List<Person>())
        .Seed(15)
        .Step("add", Fakes.Person, (list, person) => list.Add(person))
        .Invariant(list => list.Count < 3)
        .Check();
    throw new InvalidOperationException("the stateful check passed");
}
catch (FakeCheckException<StepRun<List<Person>>> failure) when (failure.Counterexample.Steps.Count == 3 && failure.Message.Contains("3. add Person {", StringComparison.Ordinal))
{
    Check(failure.Counterexample.State[0].Email, "shrunk steps");
}

// A lifecycle walks the generated model's status member, and stamps the NodaTime member named after its state.
var suspended = Fakes.Person.Seed(16)
    .Lifecycle(p => p.Status, l => l.From(Status.Active).To(Status.Suspended).EndsIn(Status.Suspended, 1))
    .Generate(5);
if (suspended.Any(p => p.Status != Status.Suspended))
    throw new InvalidOperationException("the lifecycle did not end in its end state");
if (suspended.Any(p => p.SuspendedAt is not { } at || at <= p.CreatedAt))
    throw new InvalidOperationException("the stamp of the end state is missing or before the creation time");

// Its history walks the finished graph through the generated models and agrees with the stamp.
var histories = Fakes.Person.Seed(16)
    .Lifecycle(p => p.Status, l => l.From(Status.Active).To(Status.Suspended).EndsIn(Status.Suspended, 1))
    .GenerateHistory(5);
if (histories.Any(h => h.Of(p => p.Status) is not [{ To: Status.Suspended } t] || global::NodaTime.Instant.FromDateTimeOffset(t.At) != h.Object.SuspendedAt))
    throw new InvalidOperationException("the history does not end in the end state at the time of its stamp");

// Populate walks a kept status into place, and the invalid cases break its stamp, through the generated model.
var lifecycle = Fakes.Person.Seed(16).Lifecycle(p => p.Status, l => l.From(Status.Active).To(Status.Suspended));
if (lifecycle.Populate(new Person { Status = Status.Suspended }) is not { SuspendedAt: { } kept } populated || kept <= populated.CreatedAt)
    throw new InvalidOperationException("Populate did not walk the kept status into place");
if (lifecycle.InvalidCases().Count(c => c.Member == "Status") != 3)
    throw new InvalidOperationException("the lifecycle does not have its three invalid cases");

// The synchronous Check refuses an async lambda (it would run as async void), which needs the AsyncStateMachine attribute to survive trimming.
try
{
    Fakes.Person.Seed(1).Check(async _ => await Task.Yield(), count: 1);
    throw new InvalidOperationException("Check accepted an async lambda");
}
catch (ArgumentException refused) when (refused.Message.Contains("CheckAsync", StringComparison.Ordinal))
{
}

// Objects that implement IValidatableObject pass their own Validate through the generated model.
if (Fakes.Reservation.Seed(1).Generate(200).Any(r => r.End <= r.Start))
    throw new InvalidOperationException("a reservation failed its own Validate");

Console.WriteLine($"OK: {people[0].FirstName} {people[0].LastName} <{people[0].Email}>, {people[0].Home.City}");
return 0;

static void Check(string? value, string what)
{
    if (string.IsNullOrWhiteSpace(value) || value.Contains("{{", StringComparison.Ordinal))
        throw new InvalidOperationException($"{what} failed: '{value}'");
}
