namespace Application.Customers.Schools.GetById;

public sealed class SchoolResponse
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Status { get; set; }
    public DateTime Created { get; set; }
    public DateTime? Modified { get; set; }
    public string Name { get; set; }
    public int StudentsNumber { get; set; }
    public string Country { get; set; }
    public string City { get; set; }
    public int FoundedYear { get; set; }
    public string AccreditationStatus { get; set; }
    public string? Website { get; set; }
}
