using Application.Abstractions.Messaging;

namespace Application.Customers.ClearSearchV6;

public sealed record ClearSearchV6Command : ICommand<ClearSearchV6Response>;
