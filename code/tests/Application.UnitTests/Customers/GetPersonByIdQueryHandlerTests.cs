using Application.Abstractions.Caching;
using Application.Customers.Persons.GetById;
using Application.UnitTests.Abstractions;
using Domain.Customers;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class GetPersonByIdQueryHandlerTests : BaseHandlerTest
{
    [Fact]
    public async Task Handle_Should_ReturnNotFound_WhenPersonDoesNotExist()
    {
        await using TestDbContext context = CreateDbContext();
        ICustomerCache cache = CreatePassthroughCustomerCache<PersonResponse>();

        var handler = new GetPersonByIdQueryHandler(context, cache);
        var query = new GetPersonByIdQuery(Guid.NewGuid(), Guid.NewGuid());

        Result<PersonResponse> result = await handler.Handle(query, CancellationToken.None);

        result.IsFailure.ShouldBeTrue();
        result.Error.ShouldBe(CustomerErrors.NotFound(query.Id));
    }

    [Fact]
    public async Task Handle_Should_ReturnPerson_WhenFound()
    {
        await using TestDbContext context = CreateDbContext();
        var tenantId = Guid.NewGuid();
        var person = new Person
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Status = "Active",
            Created = DateTime.UtcNow,
            Type = CustomerType.Person,
            FirstName = "Ada",
            LastName = "Lovelace"
        };
        context.Persons.Add(person);
        await context.SaveChangesAsync();

        ICustomerCache cache = CreatePassthroughCustomerCache<PersonResponse>();
        var handler = new GetPersonByIdQueryHandler(context, cache);
        var query = new GetPersonByIdQuery(person.Id, tenantId);

        Result<PersonResponse> result = await handler.Handle(query, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.FirstName.ShouldBe("Ada");
        result.Value.LastName.ShouldBe("Lovelace");
    }
}
