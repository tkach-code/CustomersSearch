using Application.Customers.Schools.Create;
using Application.UnitTests.Abstractions;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class CreateSchoolCommandHandlerTests : BaseHandlerTest
{
    private static CreateSchoolCommand Command => new()
    {
        TenantId = Guid.NewGuid(),
        Status = "Active",
        Name = "Test University",
        StudentsNumber = 100,
        Country = "GBR",
        City = "London",
        FoundedYear = 1900,
        AccreditationStatus = "Accredited"
    };

    [Fact]
    public async Task Handle_Should_PersistSchoolAndRaiseDomainEvent_WhenValid()
    {
        await using TestDbContext context = CreateDbContext();
        IDateTimeProvider dateTimeProvider = Substitute.For<IDateTimeProvider>();
        dateTimeProvider.UtcNow.Returns(DateTime.UtcNow);

        var handler = new CreateSchoolCommandHandler(context, dateTimeProvider);
        CreateSchoolCommand command = Command;

        Result<CreateSchoolResponse> result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();

        School school = await context.Schools.SingleAsync(e => e.Id == result.Value.Id);
        school.TenantId.ShouldBe(command.TenantId);
        school.Name.ShouldBe("Test University");
        school.Type.ShouldBe(CustomerType.School);
        school.DomainEvents.ShouldContain(domainEvent => domainEvent is CustomerCreatedDomainEvent);
    }
}
