using SharedKernel;

namespace Domain.Customers;

public static class CustomerErrors
{
    public static Error SearchTermRequired() => Error.Problem(
        "Customers.SearchTermRequired",
        "The search term is required.");

    public static Error NotFound(Guid customerId) => Error.NotFound(
        "Customers.NotFound",
        $"The customer with the Id = '{customerId}' was not found");
}
