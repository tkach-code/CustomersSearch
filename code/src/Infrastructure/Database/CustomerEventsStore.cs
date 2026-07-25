using Application.Abstractions.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Database;

internal sealed class CustomerEventsStore(ApplicationDbContext dbContext) : ICustomerEventsStore
{
    public Task<int> CountAsync(CancellationToken cancellationToken = default)
    {
        return dbContext.Database
            .SqlQueryRaw<int>("""SELECT COUNT(*)::int AS "Value" FROM "CustomerEvents" """)
            .SingleAsync(cancellationToken);
    }
}
