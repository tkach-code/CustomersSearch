using Bogus;
using Bogus.DataSets;
using Domain.Customers;
using Company = Domain.Customers.Company;
using Person = Domain.Customers.Person;

namespace Application.Customers.Seed;

internal static class CustomerFaker
{
    private static readonly string[] Statuses = ["Active", "Inactive", "Prospect", "Suspended"];
    private static readonly string[] AccreditationStatuses = ["Accredited", "Provisional", "Pending", "Unaccredited"];
    private static readonly string[] JurisdictionLevels = ["Federal", "State", "Regional", "Municipal", "Local"];
    private static readonly string[] SchoolKinds = ["University", "College", "Institute", "Academy", "School"];
    private static readonly string[] GovernmentKinds = ["Ministry", "Department", "Agency", "Authority", "Office"];

    public static List<Person> Persons(int count, Guid tenantId) =>
        new Faker<Person>()
            .RuleFor(p => p.Id, _ => Guid.NewGuid())
            .RuleFor(p => p.TenantId, _ => tenantId)
            .RuleFor(p => p.Type, _ => CustomerType.Person)
            .RuleFor(p => p.Status, f => f.PickRandom(Statuses))
            .RuleFor(p => p.Created, f => f.Date.PastOffset(5).UtcDateTime)
            .RuleFor(p => p.FirstName, f => f.Name.FirstName())
            .RuleFor(p => p.MiddleName, f => f.Random.Bool(0.3f) ? f.Name.FirstName() : null)
            .RuleFor(p => p.LastName, f => f.Name.LastName())
            .RuleFor(p => p.DateOfBirth, f => f.Date.Past(60, DateTime.Today.AddYears(-18)))
            .RuleFor(p => p.CountryOfResidence, f => f.Address.CountryCode(Iso3166Format.Alpha3))
            .RuleFor(p => p.EmailAddress, (f, p) => f.Internet.Email(p.FirstName, p.LastName))
            .RuleFor(p => p.Telephone, f => f.Phone.PhoneNumber("##########"))
            .RuleFor(p => p.NationalIdentificationNumber, f => f.Random.Replace("??-####-####"))
            .Generate(count);

    public static List<Company> Companies(int count, Guid tenantId) =>
        new Faker<Company>()
            .RuleFor(c => c.Id, _ => Guid.NewGuid())
            .RuleFor(c => c.TenantId, _ => tenantId)
            .RuleFor(c => c.Type, _ => CustomerType.Company)
            .RuleFor(c => c.Status, f => f.PickRandom(Statuses))
            .RuleFor(c => c.Created, f => f.Date.PastOffset(5).UtcDateTime)
            .RuleFor(c => c.RegisteredName, f => f.Company.CompanyName())
            .RuleFor(c => c.TradingName, f => f.Company.CompanyName())
            .RuleFor(c => c.AnnualRevenue, f => f.Finance.Amount(10_000m, 500_000_000m))
            .RuleFor(c => c.RegistrationNumber, f => f.Random.Replace("??########"))
            .RuleFor(c => c.CountryOfRegistration, f => f.Address.CountryCode(Iso3166Format.Alpha3))
            .RuleFor(c => c.Email, f => f.Internet.Email())
            .RuleFor(c => c.Telephone, f => f.Phone.PhoneNumber("##########"))
            .Generate(count);

    public static List<School> Schools(int count, Guid tenantId) =>
        new Faker<School>()
            .RuleFor(e => e.Id, _ => Guid.NewGuid())
            .RuleFor(e => e.TenantId, _ => tenantId)
            .RuleFor(e => e.Type, _ => CustomerType.School)
            .RuleFor(e => e.Status, f => f.PickRandom(Statuses))
            .RuleFor(e => e.Created, f => f.Date.PastOffset(5).UtcDateTime)
            .RuleFor(e => e.Name, f => $"{f.Address.City()} {f.PickRandom(SchoolKinds)}")
            .RuleFor(e => e.StudentsNumber, f => f.Random.Int(100, 50_000))
            .RuleFor(e => e.Country, f => f.Address.CountryCode(Iso3166Format.Alpha3))
            .RuleFor(e => e.City, f => f.Address.City())
            .RuleFor(e => e.FoundedYear, f => f.Random.Int(1850, DateTime.Today.Year))
            .RuleFor(e => e.AccreditationStatus, f => f.PickRandom(AccreditationStatuses))
            .RuleFor(e => e.Website, f => f.Internet.Url())
            .Generate(count);

    public static List<Government> Governments(int count, Guid tenantId) =>
        new Faker<Government>()
            .RuleFor(g => g.Id, _ => Guid.NewGuid())
            .RuleFor(g => g.TenantId, _ => tenantId)
            .RuleFor(g => g.Type, _ => CustomerType.Government)
            .RuleFor(g => g.Status, f => f.PickRandom(Statuses))
            .RuleFor(g => g.Created, f => f.Date.PastOffset(5).UtcDateTime)
            .RuleFor(g => g.Name, f => $"{f.Address.State()} {f.PickRandom(GovernmentKinds)}")
            .RuleFor(g => g.Country, f => f.Address.CountryCode(Iso3166Format.Alpha3))
            .RuleFor(g => g.Department, f => f.Commerce.Department())
            .RuleFor(g => g.City, f => f.Address.City())
            .RuleFor(g => g.Region, f => f.Address.State())
            .RuleFor(g => g.EstablishedYear, f => f.Random.Int(1800, DateTime.Today.Year))
            .RuleFor(g => g.JurisdictionLevel, f => f.PickRandom(JurisdictionLevels))
            .RuleFor(g => g.Website, f => f.Internet.Url())
            .Generate(count);
}
