using System.Reflection;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Database;

public static class DatabaseScriptRunner
{
    private const string CustomersDatabaseScriptResourceName =
        "Infrastructure.Database.Scripts.CustomersDatabase.sql";

    private const string SearchReadModelSchemaScriptResourceName =
        "Infrastructure.Database.Scripts.SearchReadModelSchema.sql";

    private const string SearchReadModelBackfillScriptResourceName =
        "Infrastructure.Database.Scripts.SearchReadModelBackfill.sql";

    private const string SearchReadModelRebuildScriptResourceName =
        "Infrastructure.Database.Scripts.SearchReadModelRebuild.sql";

    private const string SearchReadModelTrgmIndexScriptResourceName =
        "Infrastructure.Database.Scripts.SearchReadModelTrgmIndex.sql";

    private const string SearchReadModelTsvectorColumnScriptResourceName =
        "Infrastructure.Database.Scripts.SearchReadModelTsvectorColumn.sql";

    private const string CustomerEventsSchemaScriptResourceName =
        "Infrastructure.Database.Scripts.CustomerEventsSchema.sql";

    private const string CustomerEventsTriggersScriptResourceName =
        "Infrastructure.Database.Scripts.CustomerEventsTriggers.sql";

    private const string CustomerEventsPublicationScriptResourceName =
        "Infrastructure.Database.Scripts.CustomerEventsPublication.sql";

    private const string CustomerEventsReplicaSchemaScriptResourceName =
        "Infrastructure.Database.Scripts.CustomerEventsReplicaSchema.sql";

    private const string CustomerEventsSubscriptionName = "customer_events_subscription";

    private const string CustomerEventsPublicationName = "CustomerEventsPublication";

    public static void ApplyCustomersDatabaseScript(ApplicationDbContext dbContext)
    {
        ExecuteScript(dbContext, CustomersDatabaseScriptResourceName);
    }

    public static void ApplySearchReadModelSchemaScript(ApplicationDbContext dbContext)
    {
        ExecuteScript(dbContext, SearchReadModelSchemaScriptResourceName);
    }

    public static void ApplySearchReadModelBackfillScript(ApplicationDbContext dbContext)
    {
        ExecuteScript(dbContext, SearchReadModelBackfillScriptResourceName);
    }

    public static void ApplySearchReadModelTrgmIndexScript(ApplicationDbContext dbContext)
    {
        ExecuteScript(dbContext, SearchReadModelTrgmIndexScriptResourceName);
    }

    public static void ApplySearchReadModelTsvectorColumnScript(ApplicationDbContext dbContext)
    {
        ExecuteScript(dbContext, SearchReadModelTsvectorColumnScriptResourceName);
    }

    public static void ApplyCustomerEventsSchemaScript(ApplicationDbContext dbContext)
    {
        ExecuteScript(dbContext, CustomerEventsSchemaScriptResourceName);
    }

    public static void ApplyCustomerEventsTriggersScript(ApplicationDbContext dbContext)
    {
        ExecuteScript(dbContext, CustomerEventsTriggersScriptResourceName);
    }

    public static void ApplyCustomerEventsPublicationScript(ApplicationDbContext dbContext)
    {
        ExecuteScript(dbContext, CustomerEventsPublicationScriptResourceName);
    }

    public static void ApplyCustomerEventsReplicaSchemaScript(ReplicaDbContext replicaDbContext)
    {
        ExecuteScript(replicaDbContext, CustomerEventsReplicaSchemaScriptResourceName);
    }

    public static async Task EnsureCustomerEventsSubscriptionAsync(
        ReplicaDbContext replicaDbContext,
        string primaryConnectionString,
        CancellationToken cancellationToken = default)
    {
        int existing = await replicaDbContext.Database
            .SqlQueryRaw<int>(
                """
                SELECT COUNT(*)::int AS "Value" FROM pg_subscription WHERE subname = {0}
                """,
                CustomerEventsSubscriptionName)
            .SingleAsync(cancellationToken);

        if (existing > 0)
        {
            return;
        }

#pragma warning disable S2077, EF1002
        string escapedConnectionString = primaryConnectionString.Replace("'", "''");

        await replicaDbContext.Database.ExecuteSqlRawAsync(
            $"""
            CREATE SUBSCRIPTION "{CustomerEventsSubscriptionName}"
                CONNECTION '{escapedConnectionString}'
                PUBLICATION "{CustomerEventsPublicationName}"
            """,
            cancellationToken);
#pragma warning restore S2077, EF1002
    }

    public static Task<int> ApplySearchReadModelBackfillScriptAsync(
        ApplicationDbContext dbContext,
        CancellationToken cancellationToken = default)
    {
        return ExecuteScriptAsync(dbContext, SearchReadModelBackfillScriptResourceName, cancellationToken);
    }

    public static Task<int> ApplySearchReadModelRebuildScriptAsync(
        ApplicationDbContext dbContext,
        CancellationToken cancellationToken = default)
    {
        return ExecuteScriptAsync(dbContext, SearchReadModelRebuildScriptResourceName, cancellationToken);
    }

    private static void ExecuteScript(DbContext dbContext, string resourceName)
    {
        string script = ReadEmbeddedScript(resourceName);

        int retryCount = 5;
        var delay = TimeSpan.FromSeconds(5);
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

        dbContext.Database.ExecuteSqlRaw(script);
    }

    private static Task<int> ExecuteScriptAsync(
        ApplicationDbContext dbContext,
        string resourceName,
        CancellationToken cancellationToken)
    {
        string script = ReadEmbeddedScript(resourceName);

        return dbContext.Database.ExecuteSqlRawAsync(script, cancellationToken);
    }

    private static string ReadEmbeddedScript(string resourceName)
    {
        Assembly assembly = typeof(DatabaseScriptRunner).Assembly;

        using Stream stream = assembly.GetManifestResourceStream(resourceName)
            ?? throw new FileNotFoundException($"Embedded resource '{resourceName}' was not found.");

        using StreamReader reader = new(stream);

        return reader.ReadToEnd();
    }
}
