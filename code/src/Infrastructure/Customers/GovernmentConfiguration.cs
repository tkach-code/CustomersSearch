using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Customers;

internal sealed class GovernmentConfiguration : IEntityTypeConfiguration<Government>
{
    public void Configure(EntityTypeBuilder<Government> builder)
    {
        builder.ToTable(
            "GovernmentDetails",
            table =>
            {
                table.ExcludeFromMigrations();
                table.Property(g => g.Id).HasColumnName("CustomerId");
            });

        builder.Property(g => g.Name).HasColumnName("Name").HasMaxLength(200);
        builder.Property(g => g.Country).HasColumnName("Country").HasMaxLength(3);
        builder.Property(g => g.Department).HasColumnName("Department").HasMaxLength(200);
        builder.Property(g => g.City).HasColumnName("City").HasMaxLength(100);
        builder.Property(g => g.Region).HasColumnName("Region").HasMaxLength(100);
        builder.Property(g => g.EstablishedYear).HasColumnName("EstablishedYear");
        builder.Property(g => g.JurisdictionLevel).HasColumnName("JurisdictionLevel").HasMaxLength(50);
        builder.Property(g => g.Website).HasColumnName("Website").HasMaxLength(200);
    }
}
