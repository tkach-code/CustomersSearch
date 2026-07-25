using Application.Abstractions.Messaging;

namespace Application.Customers.ClearSearchV3;

public sealed record ClearSearchV3Command : ICommand<ClearSearchV3Response>;
