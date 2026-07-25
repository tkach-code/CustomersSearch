namespace Domain.Customers;

public sealed class Government : Customer
{
    public string Name { get; set; }
    public string Country { get; set; }
    public string Department { get; set; }
    public string City { get; set; }
    public string Region { get; set; }
    public int EstablishedYear { get; set; }
    public string JurisdictionLevel { get; set; }
    public string? Website { get; set; }
}
