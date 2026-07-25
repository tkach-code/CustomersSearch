using Application.Abstractions.Messaging;

namespace Application.Customers.LoadSearchV3;

public sealed record LoadSearchV3Command : ICommand<LoadSearchV3Response>;
