using Application.Customers.Governments.Delete;
using Application.UnitTests.Abstractions;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class DeleteGovernmentCommandHandlerTests : BaseHandlerTest
{
    [Fact]
    public async Task Handle_Should_ReturnNotFound_WhenGovernmentDoesNotExist()
    {
        await using TestDbContext context = CreateDbContext();
        var handler = new DeleteGovernmentCommandHandler(context);
        var command = new DeleteGovernmentCommand(Guid.NewGuid(), Guid.NewGuid());

        Result result = await handler.Handle(command, CancellationToken.None);

        result.IsFailure.ShouldBeTrue();
        result.Error.ShouldBe(CustomerErrors.NotFound(command.Id));
    }

    [Fact]
    public async Task Handle_Should_RemoveGovernment_WhenValid()
    {
        await using TestDbContext context = CreateDbContext();
        var tenantId = Guid.NewGuid();
        var government = new Government
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Status = "Active",
            Created = DateTime.UtcNow,
            Type = CustomerType.Government,
            Name = "Test Department",
            Country = "GBR",
            Department = "Testing",
            City = "London",
            Region = "Greater London",
            EstablishedYear = 1950,
            JurisdictionLevel = "National"
        };
        context.Governments.Add(government);
        await context.SaveChangesAsync();

        var handler = new DeleteGovernmentCommandHandler(context);
        var command = new DeleteGovernmentCommand(government.Id, tenantId);

        Result result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();

        bool stillExists = await context.Governments.AnyAsync(g => g.Id == government.Id);
        stillExists.ShouldBeFalse();
    }
}
