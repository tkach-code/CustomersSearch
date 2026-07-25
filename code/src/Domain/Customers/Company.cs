namespace Domain.Customers;

public sealed class Company : Customer
{
    public string RegisteredName { get; set; }
    public string TradingName { get; set; }
    public decimal AnnualRevenue { get; set; }
    public string RegistrationNumber { get; set; }
    public string CountryOfRegistration { get; set; }
    public string? Email { get; set; }
    public string? Telephone { get; set; }
}
