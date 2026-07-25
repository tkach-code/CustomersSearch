using Application.Customers.Companies.Delete;
using Application.UnitTests.Abstractions;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class DeleteCompanyCommandHandlerTests : BaseHandlerTest
{
    [Fact]
    public async Task Handle_Should_ReturnNotFound_WhenCompanyDoesNotExist()
    {
        await using TestDbContext context = CreateDbContext();
        var handler = new DeleteCompanyCommandHandler(context);
        var command = new DeleteCompanyCommand(Guid.NewGuid(), Guid.NewGuid());

        Result result = await handler.Handle(command, CancellationToken.None);

        result.IsFailure.ShouldBeTrue();
        result.Error.ShouldBe(CustomerErrors.NotFound(command.Id));
    }

    [Fact]
    public async Task Handle_Should_RemoveCompany_WhenValid()
    {
        await using TestDbContext context = CreateDbContext();
        var tenantId = Guid.NewGuid();
        var company = new Company
        {
            Id = Guid.NewGuid(),
            TenantId = tenantId,
            Status = "Active",
            Created = DateTime.UtcNow,
            Type = CustomerType.Company,
            RegisteredName = "Acme Ltd",
            TradingName = "Acme",
            AnnualRevenue = 100m,
            RegistrationNumber = "REG-1",
            CountryOfRegistration = "GBR"
        };
        context.Companies.Add(company);
        await context.SaveChangesAsync();

        var handler = new DeleteCompanyCommandHandler(context);
        var command = new DeleteCompanyCommand(company.Id, tenantId);

        Result result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();

        bool stillExists = await context.Companies.AnyAsync(c => c.Id == company.Id);
        stillExists.ShouldBeFalse();
    }
}
