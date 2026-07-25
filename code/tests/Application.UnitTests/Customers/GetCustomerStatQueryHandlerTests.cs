using Application.Abstractions.Data;
using Application.Abstractions.Search;
using Application.Customers.Seed;
using Application.Customers.Stat;
using Application.UnitTests.Abstractions;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class GetCustomerStatQueryHandlerTests : BaseHandlerTest
{
    private static ICustomerSearchReadModel SearchReadModel(int snapshotCount)
    {
        ICustomerSearchReadModel readModel = Substitute.For<ICustomerSearchReadModel>();
        readModel.CountAsync(Arg.Any<CancellationToken>()).Returns(snapshotCount);
        return readModel;
    }

    private static ICustomerEventsStore CustomerEventsStore(int count)
    {
        ICustomerEventsStore store = Substitute.For<ICustomerEventsStore>();
        store.CountAsync(Arg.Any<CancellationToken>()).Returns(count);
        return store;
    }

    private static ICustomerEventsReplica CustomerEventsReplica(int? count)
    {
        ICustomerEventsReplica replica = Substitute.For<ICustomerEventsReplica>();
        replica.CountAsync(Arg.Any<CancellationToken>()).Returns(count);
        return replica;
    }

    private static ICustomerSearchIndex SearchIndex(int count)
    {
        ICustomerSearchIndex index = Substitute.For<ICustomerSearchIndex>();
        index.CountAsync(Arg.Any<CancellationToken>()).Returns(count);
        return index;
    }

    [Fact]
    public async Task Handle_Should_ReturnZeroCounts_WhenNoCustomersExist()
    {
        await using TestDbContext context = CreateDbContext();
        var handler = new GetCustomerStatQueryHandler(
            context, SearchReadModel(0), CustomerEventsStore(0), CustomerEventsReplica(0), SearchIndex(0));

        Result<CustomerStatResponse> result = await handler.Handle(new GetCustomerStatQuery(), CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Total.ShouldBe(0);
        result.Value.Persons.ShouldBe(0);
        result.Value.SearchSnapshot.ShouldBe(0);
        result.Value.CustomerEvents.ShouldBe(0);
        result.Value.CustomerEventsReplica.ShouldBe(0);
        result.Value.SearchIndex.ShouldBe(0);
    }

    [Fact]
    public async Task Handle_Should_ReturnCountsPerType_AndDownstreamCounts_WhenCustomersExist()
    {
        await using TestDbContext context = CreateDbContext();
        var tenantId = Guid.NewGuid();

        context.Persons.AddRange(CustomerFaker.Persons(2, tenantId));
        context.Companies.AddRange(CustomerFaker.Companies(3, tenantId));
        context.Schools.AddRange(CustomerFaker.Schools(1, tenantId));
        context.Governments.AddRange(CustomerFaker.Governments(4, tenantId));
        await context.SaveChangesAsync();

        var handler = new GetCustomerStatQueryHandler(
            context, SearchReadModel(7), CustomerEventsStore(5), CustomerEventsReplica(4), SearchIndex(3));

        Result<CustomerStatResponse> result = await handler.Handle(new GetCustomerStatQuery(), CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Persons.ShouldBe(2);
        result.Value.Companies.ShouldBe(3);
        result.Value.Schools.ShouldBe(1);
        result.Value.Governments.ShouldBe(4);
        result.Value.Total.ShouldBe(10);
        result.Value.SearchSnapshot.ShouldBe(7);
        result.Value.CustomerEvents.ShouldBe(5);
        result.Value.CustomerEventsReplica.ShouldBe(4);
        result.Value.SearchIndex.ShouldBe(3);
    }

    [Fact]
    public async Task Handle_Should_ReportNullCustomerEventsReplica_WhenReplicaIsUnavailable()
    {
        await using TestDbContext context = CreateDbContext();
        var handler = new GetCustomerStatQueryHandler(
            context, SearchReadModel(0), CustomerEventsStore(0), CustomerEventsReplica(null), SearchIndex(0));

        Result<CustomerStatResponse> result = await handler.Handle(new GetCustomerStatQuery(), CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.CustomerEventsReplica.ShouldBeNull();
    }
}
