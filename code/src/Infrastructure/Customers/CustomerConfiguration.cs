using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Customers;

internal sealed class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable(
            "Customers",
            table =>
            {
                table.ExcludeFromMigrations();
                table.Property(c => c.Id).HasColumnName("Id");
            });

        builder.HasKey(c => c.Id);

        builder.Property(c => c.TenantId).HasColumnName("TenantId");
        builder.Property(c => c.Status).HasColumnName("Status").HasMaxLength(25);
        builder.Property(c => c.Created).HasColumnName("Created");
        builder.Property(c => c.Modified).HasColumnName("Modified");

        builder.Property(c => c.Type)
            .HasColumnName("Type")
            .HasConversion<string>()
            .HasMaxLength(21);

        builder.HasIndex(c => new { c.TenantId, c.Type }).HasDatabaseName("IX_Customers_TenantId_Type");
    }
}
