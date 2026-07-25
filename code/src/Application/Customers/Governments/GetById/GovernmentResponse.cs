namespace Application.Customers.Governments.GetById;

public sealed class GovernmentResponse
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Status { get; set; }
    public DateTime Created { get; set; }
    public DateTime? Modified { get; set; }
    public string Name { get; set; }
    public string Country { get; set; }
    public string Department { get; set; }
    public string City { get; set; }
    public string Region { get; set; }
    public int EstablishedYear { get; set; }
    public string JurisdictionLevel { get; set; }
    public string? Website { get; set; }
}
