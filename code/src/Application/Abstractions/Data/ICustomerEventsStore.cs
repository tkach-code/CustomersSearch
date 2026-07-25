namespace Application.Abstractions.Data;

public interface ICustomerEventsStore
{
    Task<int> CountAsync(CancellationToken cancellationToken = default);
}
