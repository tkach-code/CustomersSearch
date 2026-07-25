using Application.Abstractions.Messaging;

namespace Application.Customers.Schools.Update;

public sealed class UpdateSchoolCommand : ICommand
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Status { get; set; }
    public string Name { get; set; }
    public int StudentsNumber { get; set; }
    public string Country { get; set; }
    public string City { get; set; }
    public int FoundedYear { get; set; }
    public string AccreditationStatus { get; set; }
    public string? Website { get; set; }
}
