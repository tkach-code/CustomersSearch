using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Outbox;

internal sealed class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.HasKey(message => message.Id);

        builder.Property(message => message.Type).HasMaxLength(200).IsRequired();

        builder.Property(message => message.Content).IsRequired();

        builder.HasIndex(message => message.ProcessedOnUtc)
            .HasFilter("processed_on_utc IS NULL");
    }
}
