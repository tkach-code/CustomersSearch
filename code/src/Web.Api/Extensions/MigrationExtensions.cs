using Infrastructure.Database;
using Microsoft.EntityFrameworkCore;

namespace Web.Api.Extensions;

public static class MigrationExtensions
{
    public static void ApplyMigrations(this IApplicationBuilder app)
    {
        using IServiceScope scope = app.ApplicationServices.CreateScope();

        using ApplicationDbContext dbContext =
            scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        int retryCount = 10;
        var delay = TimeSpan.FromSeconds(7);
        for (int i = 0; i < retryCount; i++)
        {
            try
            {
                if (dbContext.Database.CanConnect())
                {
                    break;
                }
            }
            catch
            {
                if (i == retryCount - 1)
                {
                    throw;
                }

                Thread.Sleep(delay);
            }
        }
        
        dbContext.Database.Migrate();

        DatabaseScriptRunner.ApplyCustomersDatabaseScript(dbContext);
        DatabaseScriptRunner.ApplySearchReadModelSchemaScript(dbContext);
        DatabaseScriptRunner.ApplySearchReadModelTrgmIndexScript(dbContext);
        DatabaseScriptRunner.ApplySearchReadModelTsvectorColumnScript(dbContext);
        DatabaseScriptRunner.ApplyCustomerEventsSchemaScript(dbContext);
        DatabaseScriptRunner.ApplyCustomerEventsTriggersScript(dbContext);
        DatabaseScriptRunner.ApplyCustomerEventsPublicationScript(dbContext);
    }

    public static async Task ApplyReplicaSetupAsync(this IApplicationBuilder app, CancellationToken cancellationToken = default)
    {
        using IServiceScope scope = app.ApplicationServices.CreateScope();

        ReplicaDbContext replicaDbContext = scope.ServiceProvider.GetRequiredService<ReplicaDbContext>();

        int retryCount = 10;
        var delay = TimeSpan.FromSeconds(7);
        for (int i = 0; i < retryCount; i++)
        {
            try
            {
                if (await replicaDbContext.Database.CanConnectAsync(cancellationToken))
                {
                    break;
                }
            }
            catch
            {
                if (i == retryCount - 1)
                {
                    throw;
                }

                await Task.Delay(delay, cancellationToken);
            }
        }

        DatabaseScriptRunner.ApplyCustomerEventsReplicaSchemaScript(replicaDbContext);

        IConfiguration configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();
        string primaryConnectionString = configuration["Replication:PrimaryConnectionString"]!;

        await DatabaseScriptRunner.EnsureCustomerEventsSubscriptionAsync(
            replicaDbContext,
            primaryConnectionString,
            cancellationToken);
    }
}
