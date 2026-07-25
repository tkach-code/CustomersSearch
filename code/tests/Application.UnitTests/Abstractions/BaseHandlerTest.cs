using Application.Abstractions.Caching;
using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.DependencyInjection;

namespace Application.UnitTests.Abstractions;

public abstract class BaseHandlerTest
{
    protected static TestDbContext CreateDbContext()
    {
        DbContextOptions<TestDbContext> options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase($"customers-db-{Guid.NewGuid()}")
            .Options;

        return new TestDbContext(options);
    }

    protected static HybridCache CreateCache()
    {
        var services = new ServiceCollection();

#pragma warning disable EXTEXP0018
        services.AddHybridCache();
#pragma warning restore EXTEXP0018

        return services.BuildServiceProvider().GetRequiredService<HybridCache>();
    }

    protected static ICustomerCache CreatePassthroughCustomerCache<T>() where T : class
    {
        ICustomerCache cache = Substitute.For<ICustomerCache>();

        cache.GetOrCreateByIdAsync(
                Arg.Any<Guid>(),
                Arg.Any<CustomerType>(),
                Arg.Any<Guid>(),
                Arg.Any<Func<CancellationToken, Task<T?>>>(),
                Arg.Any<CancellationToken>())
            .Returns(callInfo => callInfo.Arg<Func<CancellationToken, Task<T?>>>()!(CancellationToken.None));

        cache.GetOrCreateListAsync(
                Arg.Any<Guid>(),
                Arg.Any<CustomerType>(),
                Arg.Any<Func<CancellationToken, Task<T?>>>(),
                Arg.Any<CancellationToken>())
            .Returns(callInfo => callInfo.Arg<Func<CancellationToken, Task<T?>>>()!(CancellationToken.None));

        return cache;
    }
}
