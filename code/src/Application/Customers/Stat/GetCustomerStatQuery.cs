using Application.Abstractions.Messaging;

namespace Application.Customers.Stat;

public sealed record GetCustomerStatQuery : IQuery<CustomerStatResponse>;
