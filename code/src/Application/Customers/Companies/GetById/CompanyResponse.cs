namespace Application.Customers.Companies.GetById;

public sealed class CompanyResponse
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Status { get; set; }
    public DateTime Created { get; set; }
    public DateTime? Modified { get; set; }
    public string RegisteredName { get; set; }
    public string TradingName { get; set; }
    public decimal AnnualRevenue { get; set; }
    public string RegistrationNumber { get; set; }
    public string CountryOfRegistration { get; set; }
    public string? Email { get; set; }
    public string? Telephone { get; set; }
}
