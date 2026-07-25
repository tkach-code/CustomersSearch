using Application.Abstractions.Caching;
using Application.Abstractions.Data;
using Application.Abstractions.Search;
using Application.Customers.SyncCustomer;
using Domain.Customers;
using SharedKernel;

namespace Application.UnitTests.Customers;

public sealed class SyncCustomerCommandHandlerTests
{
    [Fact]
    public async Task Handle_Should_DeleteFromBothStoresAndInvalidateCache_WhenEventTypeIsDeleted()
    {
        ICustomerSearchReadModel readModel = Substitute.For<ICustomerSearchReadModel>();
        ICustomerSearchIndex searchIndex = Substitute.For<ICustomerSearchIndex>();
        ICustomerCache cache = Substitute.For<ICustomerCache>();
        var handler = new SyncCustomerCommandHandler(readModel, searchIndex, cache);

        var customerId = Guid.NewGuid();
        var tenantId = Guid.NewGuid();
        var command = new SyncCustomerCommand(customerId, CustomerSyncEventType.Deleted, tenantId, CustomerType.Person);

        Result<SyncCustomerResponse> result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Synced.ShouldBeTrue();
        await readModel.Received(1).DeleteCustomerAsync(customerId, Arg.Any<CancellationToken>());
        await searchIndex.Received(1).DeleteCustomerAsync(customerId, Arg.Any<CancellationToken>());
        await readModel.DidNotReceive().UpsertCustomerAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>());
        await cache.Received(1).InvalidateCustomerAsync(
            tenantId, CustomerType.Person, customerId, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_Should_SkipCacheInvalidation_WhenDeletedWithoutTenantIdOrType()
    {
        ICustomerSearchReadModel readModel = Substitute.For<ICustomerSearchReadModel>();
        ICustomerSearchIndex searchIndex = Substitute.For<ICustomerSearchIndex>();
        ICustomerCache cache = Substitute.For<ICustomerCache>();
        var handler = new SyncCustomerCommandHandler(readModel, searchIndex, cache);

        var command = new SyncCustomerCommand(Guid.NewGuid(), CustomerSyncEventType.Deleted);

        Result<SyncCustomerResponse> result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        await cache.DidNotReceive().InvalidateCustomerAsync(
            Arg.Any<Guid>(), Arg.Any<CustomerType>(), Arg.Any<Guid>(), Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData(CustomerSyncEventType.Created)]
    [InlineData(CustomerSyncEventType.Updated)]
    public async Task Handle_Should_UpsertThenIndexThenInvalidateCache_WhenCustomerStillExists(
        CustomerSyncEventType eventType)
    {
        var customerId = Guid.NewGuid();
        var info = new CustomerSyncInfo(Guid.NewGuid(), CustomerType.Company);

        ICustomerSearchReadModel readModel = Substitute.For<ICustomerSearchReadModel>();
        readModel.UpsertCustomerAsync(customerId, Arg.Any<CancellationToken>()).Returns(info);

        ICustomerSearchIndex searchIndex = Substitute.For<ICustomerSearchIndex>();
        ICustomerCache cache = Substitute.For<ICustomerCache>();
        var handler = new SyncCustomerCommandHandler(readModel, searchIndex, cache);

        var command = new SyncCustomerCommand(customerId, eventType);

        Result<SyncCustomerResponse> result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Synced.ShouldBeTrue();
        await searchIndex.Received(1).IndexCustomerAsync(customerId, Arg.Any<CancellationToken>());
        await readModel.DidNotReceive().DeleteCustomerAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>());
        await cache.Received(1).InvalidateCustomerAsync(
            info.TenantId, info.Type, customerId, Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_Should_NoOp_WhenCustomerNoLongerExists()
    {
        var customerId = Guid.NewGuid();

        ICustomerSearchReadModel readModel = Substitute.For<ICustomerSearchReadModel>();
        readModel.UpsertCustomerAsync(customerId, Arg.Any<CancellationToken>())
            .Returns((CustomerSyncInfo?)null);

        ICustomerSearchIndex searchIndex = Substitute.For<ICustomerSearchIndex>();
        ICustomerCache cache = Substitute.For<ICustomerCache>();
        var handler = new SyncCustomerCommandHandler(readModel, searchIndex, cache);

        var command = new SyncCustomerCommand(customerId, CustomerSyncEventType.Created);

        Result<SyncCustomerResponse> result = await handler.Handle(command, CancellationToken.None);

        result.IsSuccess.ShouldBeTrue();
        result.Value.Synced.ShouldBeFalse();
        await searchIndex.DidNotReceive().IndexCustomerAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>());
        await cache.DidNotReceive().InvalidateCustomerAsync(
            Arg.Any<Guid>(), Arg.Any<CustomerType>(), Arg.Any<Guid>(), Arg.Any<CancellationToken>());
    }
}
