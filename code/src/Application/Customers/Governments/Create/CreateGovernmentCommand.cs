using Application.Abstractions.Messaging;

namespace Application.Customers.Governments.Create;

public sealed class CreateGovernmentCommand : ICommand<CreateGovernmentResponse>
{
    public Guid TenantId { get; set; }
    public string Status { get; set; }
    public string Name { get; set; }
    public string Country { get; set; }
    public string Department { get; set; }
    public string City { get; set; }
    public string Region { get; set; }
    public int EstablishedYear { get; set; }
    public string JurisdictionLevel { get; set; }
    public string? Website { get; set; }
}
