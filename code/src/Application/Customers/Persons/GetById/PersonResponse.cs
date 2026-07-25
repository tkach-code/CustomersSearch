namespace Application.Customers.Persons.GetById;

public sealed class PersonResponse
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Status { get; set; }
    public DateTime Created { get; set; }
    public DateTime? Modified { get; set; }
    public string FirstName { get; set; }
    public string? MiddleName { get; set; }
    public string LastName { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? CountryOfResidence { get; set; }
    public string? EmailAddress { get; set; }
    public string? Telephone { get; set; }
    public string? NationalIdentificationNumber { get; set; }
}
