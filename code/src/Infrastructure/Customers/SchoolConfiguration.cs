using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Customers;

internal sealed class SchoolConfiguration : IEntityTypeConfiguration<School>
{
    public void Configure(EntityTypeBuilder<School> builder)
    {
        builder.ToTable(
            "SchoolDetails",
            table =>
            {
                table.ExcludeFromMigrations();
                table.Property(e => e.Id).HasColumnName("CustomerId");
            });

        builder.Property(e => e.Name).HasColumnName("Name").HasMaxLength(200);
        builder.Property(e => e.StudentsNumber).HasColumnName("StudentsNumber");
        builder.Property(e => e.Country).HasColumnName("Country").HasMaxLength(3);
        builder.Property(e => e.City).HasColumnName("City").HasMaxLength(100);
        builder.Property(e => e.FoundedYear).HasColumnName("FoundedYear");
        builder.Property(e => e.AccreditationStatus).HasColumnName("AccreditationStatus").HasMaxLength(50);
        builder.Property(e => e.Website).HasColumnName("Website").HasMaxLength(200);
    }
}
