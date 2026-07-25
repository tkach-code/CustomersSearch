using Application.Abstractions.Caching;
using Application.Customers.Schools.GetById;
using Application.UnitTests.Abstractions;
using Domain.Customers;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class GetSchoolByIdQueryHandlerTests : BaseHandlerTest
{
    [Fact]
    public async Task Handle_Should_ReturnNotFound_WhenSchoolDoesNotExist()
    {
        await using TestDbContext context = CreateDbContext();
        ICustomerCache cache = CreatePassthroughCustomerCache<SchoolResponse>();

        var handler = new GetSchoolByIdQueryHandler(context, cache);
        var query = new GetSchoolByIdQuery(Guid.NewGuid(), Guid.NewGuid());

        Result<SchoolResponse> result = await handler.Handle(query, CancellationToken.None);

        result.IsFailure.ShouldBeTrue();
        result.Error.ShouldBe(CustomerErrors.NotFound(query.Id));
    }

    [Fact]
    public async Task Handle_Should_ReturnSchool_WhenFound()
    {
        await using TestDbContext context = CreateDbContext();
        var tenantId = Guid.NewGuid();
        var school = new School
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Status = "Active",
            Created = DateTime.UtcNow,
            Type = CustomerType.School,
            Name = "Test University",
            StudentsNumber = 100,
            Country = "GBR",
            City = "London",
            FoundedYear = 1900,
            AccreditationStatus = "Accredited"
        };
        context.Schools.Add(school);
        await context.SaveChangesAsync();

        ICustomerCache cache = CreatePassthroughCustomerCache<SchoolResponse>();
        var handler = new GetSchoolByIdQueryHandler(context, cache);
        var query = new GetSchoolByIdQuery(school.Id, tenantId);

        Result<SchoolResponse> result = await handler.Handle(query, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Name.ShouldBe("Test University");
    }
}
