using Application;
using Infrastructure;
using Microsoft.AspNetCore.Builder;
using Serilog;
using Worker;
using Worker.Endpoints;
using Worker.Extensions;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddSerilog((_, loggerConfig) => loggerConfig.ReadFrom.Configuration(builder.Configuration));

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

builder.Services.AddHostedService<OutboxRelayHostedService>();
builder.Services.AddHostedService<CustomerEventConsumerHostedService>();
builder.Services.AddHostedService<CustomerSearchFullSyncHostedService>();
builder.Services.AddHostedService<SearchSnapshotReconciliationHostedService>();

WebApplication app = builder.Build();

RootEndpoint.Map(app);

app.UseStartupReadinessLog();

await app.RunAsync();

namespace Worker
{
    public partial class Program;
}
