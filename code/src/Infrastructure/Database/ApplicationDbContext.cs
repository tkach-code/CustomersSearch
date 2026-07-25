using System.Text.Json;
using Application.Abstractions.Data;
using Domain.Customers;
using Domain.Todos;
using Domain.Users;
using Infrastructure.DomainEvents;
using Infrastructure.Outbox;
using Microsoft.EntityFrameworkCore;
using SharedKernel;

namespace Infrastructure.Database;

public sealed class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options,
    IDomainEventsDispatcher domainEventsDispatcher,
    IDateTimeProvider dateTimeProvider)
    : DbContext(options), IApplicationDbContext
{
    public DbSet<User> Users { get; set; }

    public DbSet<RefreshToken> RefreshTokens { get; set; }

    public DbSet<TodoItem> TodoItems { get; set; }

    public DbSet<Customer> Customers { get; set; }

    public DbSet<Person> Persons { get; set; }

    public DbSet<Company> Companies { get; set; }

    public DbSet<School> Schools { get; set; }

    public DbSet<Government> Governments { get; set; }

    public DbSet<OutboxMessage> OutboxMessages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schemas.Default);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }

    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        List<IDomainEvent> domainEvents = ExtractDomainEvents();
        AddOutboxMessages(domainEvents);

        int result = await base.SaveChangesAsync(cancellationToken);

        await PublishDomainEventsAsync(domainEvents);

        return result;
    }

    private async Task PublishDomainEventsAsync(IEnumerable<IDomainEvent> domainEvents)
    {
        await domainEventsDispatcher.DispatchAsync(domainEvents);
    }

    private void AddOutboxMessages(IEnumerable<IDomainEvent> domainEvents)
    {
        IEnumerable<OutboxMessage> outboxMessages = domainEvents
            .Where(domainEvent => domainEvent is CustomerCreatedDomainEvent
                or CustomerUpdatedDomainEvent
                or CustomerDeletedDomainEvent)
            .Select(domainEvent => new OutboxMessage
            {
                Id = Guid.NewGuid(),
                Type = domainEvent.GetType().Name,
                Content = JsonSerializer.Serialize(domainEvent, domainEvent.GetType()),
                OccurredOnUtc = dateTimeProvider.UtcNow
            });

        OutboxMessages.AddRange(outboxMessages);
    }

    private List<IDomainEvent> ExtractDomainEvents()
    {
        var domainEvents = ChangeTracker
            .Entries<Entity>()
            .Select(entry => entry.Entity)
            .SelectMany(entity =>
            {
                List<IDomainEvent> domainEvents = entity.DomainEvents;

                entity.ClearDomainEvents();

                return domainEvents;
            })
            .ToList();
        return domainEvents;
    }
}
