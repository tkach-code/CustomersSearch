using DotNet.Testcontainers.Builders;
using DotNet.Testcontainers.Networks;
using Infrastructure.Database;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

namespace IntegrationTests;

public sealed class ReplicaIntegrationTestWebAppFactory : WebApplicationFactory<Web.Api.Program>, IAsyncLifetime
{
    private const string PrimaryNetworkAlias = "postgres-primary";

    private readonly INetwork _network = new NetworkBuilder().Build();

    private readonly PostgreSqlContainer _primaryContainer;
    private readonly PostgreSqlContainer _replicaContainer;

    public ReplicaIntegrationTestWebAppFactory()
    {
        _primaryContainer = new PostgreSqlBuilder("postgres:17")
            .WithDatabase("customers-db")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .WithNetwork(_network)
            .WithNetworkAliases(PrimaryNetworkAlias)
            .WithCommand("-c", "wal_level=logical", "-c", "max_replication_slots=10", "-c", "max_wal_senders=10")
            .Build();

        _replicaContainer = new PostgreSqlBuilder("postgres:17")
            .WithDatabase("customers-db")
            .WithUsername("postgres")
            .WithPassword("postgres")
            .WithNetwork(_network)
            .WithNetworkAliases("postgres-replica")
            .Build();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Database", _primaryContainer.GetConnectionString());
        builder.UseSetting("ConnectionStrings:ReadReplica", _replicaContainer.GetConnectionString());
        builder.UseSetting(
            "Replication:PrimaryConnectionString",
            $"host={PrimaryNetworkAlias} port=5432 dbname=customers-db user=postgres password=postgres");

        builder.UseSetting("OpenSearch:Uri", "http://opensearch.invalid:9200");
        builder.UseSetting("RabbitMq:Uri", "amqp://guest:guest@rabbitmq.invalid:5672");
        builder.UseSetting("Redis:ConnectionString", "redis.invalid:6379");

        builder.UseSetting("Jwt:Secret", "super-duper-secret-value-that-should-be-in-user-secrets");
        builder.UseSetting("Jwt:Issuer", "customers-api");
        builder.UseSetting("Jwt:Audience", "developers");
        builder.UseSetting("Jwt:ExpirationInMinutes", "60");

        builder.UseSetting("RateLimiting:Global:PermitLimit", "100000");
        builder.UseSetting("RateLimiting:Authentication:PermitLimit", "100000");
    }

    public async Task InitializeAsync()
    {
        await _network.CreateAsync();

        await Task.WhenAll(_primaryContainer.StartAsync(), _replicaContainer.StartAsync());

        using IServiceScope scope = Services.CreateScope();

        ApplicationDbContext dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await dbContext.Database.MigrateAsync();

        DatabaseScriptRunner.ApplyCustomersDatabaseScript(dbContext);
        DatabaseScriptRunner.ApplySearchReadModelSchemaScript(dbContext);
        DatabaseScriptRunner.ApplyCustomerEventsSchemaScript(dbContext);
        DatabaseScriptRunner.ApplyCustomerEventsTriggersScript(dbContext);
        DatabaseScriptRunner.ApplyCustomerEventsPublicationScript(dbContext);

        ReplicaDbContext replicaDbContext = scope.ServiceProvider.GetRequiredService<ReplicaDbContext>();
        DatabaseScriptRunner.ApplyCustomerEventsReplicaSchemaScript(replicaDbContext);

        await DatabaseScriptRunner.EnsureCustomerEventsSubscriptionAsync(
            replicaDbContext,
            $"host={PrimaryNetworkAlias} port=5432 dbname=customers-db user=postgres password=postgres");
    }

    public new async Task DisposeAsync()
    {
        await base.DisposeAsync();

        await _primaryContainer.DisposeAsync();
        await _replicaContainer.DisposeAsync();
        await _network.DeleteAsync();
    }
}
