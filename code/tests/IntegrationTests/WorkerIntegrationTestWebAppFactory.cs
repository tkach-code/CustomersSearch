using Infrastructure.Database;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.OpenSearch;
using Testcontainers.PostgreSql;
using Testcontainers.RabbitMq;
using Testcontainers.Redis;

namespace IntegrationTests;

public sealed class WorkerIntegrationTestWebAppFactory : WebApplicationFactory<Worker.Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _dbContainer = new PostgreSqlBuilder("postgres:17")
        .WithDatabase("customers-db")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();

    private readonly OpenSearchContainer _openSearchContainer = new OpenSearchBuilder("opensearchproject/opensearch:2.19.6")
        .WithSecurityEnabled(false)
        .Build();

    private readonly RabbitMqContainer _rabbitMqContainer = new RabbitMqBuilder("rabbitmq:4.3.3-management")
        .Build();

    private readonly RedisContainer _redisContainer = new RedisBuilder("redis:8.8.0")
        .Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:Database", _dbContainer.GetConnectionString());
        builder.UseSetting("OpenSearch:Uri", _openSearchContainer.GetConnectionString());
        builder.UseSetting("RabbitMq:Uri", _rabbitMqContainer.GetConnectionString());
        builder.UseSetting("Redis:ConnectionString", _redisContainer.GetConnectionString());
    }

    public async Task InitializeAsync()
    {
        await Task.WhenAll(
            _dbContainer.StartAsync(),
            _openSearchContainer.StartAsync(),
            _rabbitMqContainer.StartAsync(),
            _redisContainer.StartAsync());

        using IServiceScope scope = Services.CreateScope();
        ApplicationDbContext dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await dbContext.Database.MigrateAsync();

        DatabaseScriptRunner.ApplyCustomersDatabaseScript(dbContext);
        DatabaseScriptRunner.ApplySearchReadModelSchemaScript(dbContext);
    }

    public new async Task DisposeAsync()
    {
        await base.DisposeAsync();

        await _dbContainer.DisposeAsync();
        await _openSearchContainer.DisposeAsync();
        await _rabbitMqContainer.DisposeAsync();
        await _redisContainer.DisposeAsync();
    }
}
