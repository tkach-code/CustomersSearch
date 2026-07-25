namespace Application.Abstractions.Instrumentation;

public interface IRequestTimings
{
    void Add(string category, TimeSpan duration);
    IReadOnlyCollection<RequestTiming> Snapshot();
}

public sealed record RequestTiming(string Category, TimeSpan Duration, int Count);
