namespace Application.Customers.Stat;

public sealed record CustomerStatResponse(
    int Persons,
    int Companies,
    int Schools,
    int Governments,
    int SearchSnapshot,
    int CustomerEvents,
    int? CustomerEventsReplica,
    int SearchIndex)
{
    public int Total => Persons + Companies + Schools + Governments;
}
