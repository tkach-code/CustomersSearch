using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Customers;

internal sealed class PersonConfiguration : IEntityTypeConfiguration<Person>
{
    public void Configure(EntityTypeBuilder<Person> builder)
    {
        builder.ToTable(
            "PersonDetails",
            table =>
            {
                table.ExcludeFromMigrations();
                table.Property(p => p.Id).HasColumnName("CustomerId");
            });

        builder.Property(p => p.FirstName).HasColumnName("FirstName").HasMaxLength(200);
        builder.Property(p => p.MiddleName).HasColumnName("MiddleName").HasMaxLength(200);
        builder.Property(p => p.LastName).HasColumnName("LastName").HasMaxLength(200);
        builder.Property(p => p.DateOfBirth).HasColumnName("DateOfBirth").HasColumnType("date");
        builder.Property(p => p.CountryOfResidence).HasColumnName("CountryOfResidence").HasMaxLength(3);
        builder.Property(p => p.EmailAddress).HasColumnName("EmailAddress").HasMaxLength(254);
        builder.Property(p => p.Telephone).HasColumnName("Telephone").HasMaxLength(50);
        builder.Property(p => p.NationalIdentificationNumber)
            .HasColumnName("NationalIdentificationNumber")
            .HasMaxLength(50);
    }
}
