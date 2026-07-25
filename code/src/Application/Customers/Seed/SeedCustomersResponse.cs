namespace Application.Customers.Seed;

public sealed record SeedCustomersResponse(
    Guid TenantId,
    CustomerTypeCounts Generated,
    CustomerTypeCounts TotalsInDatabase);

public sealed record CustomerTypeCounts(int Persons, int Companies, int Schools, int Governments)
{
    public int Total => Persons + Companies + Schools + Governments;
}
