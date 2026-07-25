using Application.Abstractions.Messaging;

namespace Application.Customers.Seed;

public sealed class SeedCustomersCommand : ICommand<SeedCustomersResponse>
{
    public int Persons { get; set; }
    public int Companies { get; set; }
    public int Schools { get; set; }
    public int Governments { get; set; }
    public Guid? TenantId { get; set; }
}
