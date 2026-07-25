namespace Domain.Customers;

public sealed class Person : Customer
{
    public string FirstName { get; set; }
    public string? MiddleName { get; set; }
    public string LastName { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public string? CountryOfResidence { get; set; }
    public string? EmailAddress { get; set; }
    public string? Telephone { get; set; }
    public string? NationalIdentificationNumber { get; set; }
}
