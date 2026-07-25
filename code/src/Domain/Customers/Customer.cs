using SharedKernel;

namespace Domain.Customers;

public abstract class Customer : Entity
{
    public Guid Id { get; set; }
    public Guid TenantId { get; set; }
    public string Status { get; set; }
    public DateTime Created { get; set; }
    public DateTime? Modified { get; set; }
    public CustomerType Type { get; set; }
}
