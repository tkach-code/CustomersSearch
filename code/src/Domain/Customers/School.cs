namespace Domain.Customers;

public sealed class School : Customer
{
    public string Name { get; set; }
    public int StudentsNumber { get; set; }
    public string Country { get; set; }
    public string City { get; set; }
    public int FoundedYear { get; set; }
    public string AccreditationStatus { get; set; }
    public string? Website { get; set; }
}
