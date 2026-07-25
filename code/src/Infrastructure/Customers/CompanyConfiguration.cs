using Domain.Customers;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Customers;

internal sealed class CompanyConfiguration : IEntityTypeConfiguration<Company>
{
    public void Configure(EntityTypeBuilder<Company> builder)
    {
        builder.ToTable(
            "CompanyDetails",
            table =>
            {
                table.ExcludeFromMigrations();
                table.Property(c => c.Id).HasColumnName("CustomerId");
            });

        builder.Property(c => c.RegisteredName).HasColumnName("RegisteredName").HasMaxLength(200);
        builder.Property(c => c.TradingName).HasColumnName("TradingName").HasMaxLength(200);
        builder.Property(c => c.AnnualRevenue).HasColumnName("AnnualRevenue").HasColumnType("numeric(18, 2)");
        builder.Property(c => c.RegistrationNumber).HasColumnName("RegistrationNumber").HasMaxLength(200);
        builder.Property(c => c.CountryOfRegistration).HasColumnName("CountryOfRegistration").HasMaxLength(3);
        builder.Property(c => c.Email).HasColumnName("Email").HasMaxLength(200);
        builder.Property(c => c.Telephone).HasColumnName("Telephone").HasMaxLength(200);
    }
}
