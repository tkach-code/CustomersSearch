using Application.Abstractions.Data;
using Application.Abstractions.Messaging;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.Customers.Seed;

internal sealed class SeedCustomersCommandHandler(IApplicationDbContext context)
    : ICommandHandler<SeedCustomersCommand, SeedCustomersResponse>
{
    public async Task<Result<SeedCustomersResponse>> Handle(
        SeedCustomersCommand command,
        CancellationToken cancellationToken)
    {
        Guid tenantId = command.TenantId ?? Guid.NewGuid();

        List<Person> persons = CustomerFaker.Persons(command.Persons, tenantId);
        List<Company> companies = CustomerFaker.Companies(command.Companies, tenantId);
        List<School> schools = CustomerFaker.Schools(command.Schools, tenantId);
        List<Government> governments = CustomerFaker.Governments(command.Governments, tenantId);

        context.Persons.AddRange(persons);
        context.Companies.AddRange(companies);
        context.Schools.AddRange(schools);
        context.Governments.AddRange(governments);

        await context.SaveChangesAsync(cancellationToken);

        Dictionary<CustomerType, int> totals = await context.Customers
            .GroupBy(c => c.Type)
            .Select(g => new { Type = g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Type, x => x.Count, cancellationToken);

        var generated = new CustomerTypeCounts(
            persons.Count,
            companies.Count,
            schools.Count,
            governments.Count);

        var totalsInDatabase = new CustomerTypeCounts(
            totals.GetValueOrDefault(CustomerType.Person),
            totals.GetValueOrDefault(CustomerType.Company),
            totals.GetValueOrDefault(CustomerType.School),
            totals.GetValueOrDefault(CustomerType.Government));

        return new SeedCustomersResponse(tenantId, generated, totalsInDatabase);
    }
}
