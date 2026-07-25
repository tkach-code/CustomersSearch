using System.Collections.Concurrent;

namespace Application.Abstractions.Instrumentation;

internal sealed class RequestTimings : IRequestTimings
{
    private readonly ConcurrentDictionary<string, Entry> _entries = new(StringComparer.Ordinal);

    public void Add(string category, TimeSpan duration)
    {
        _entries.AddOrUpdate(
            category,
            _ => new Entry(duration.Ticks, 1),
            (_, existing) => new Entry(existing.Ticks + duration.Ticks, existing.Count + 1));
    }

    public IReadOnlyCollection<RequestTiming> Snapshot() =>
        _entries
            .Select(kvp => new RequestTiming(kvp.Key, TimeSpan.FromTicks(kvp.Value.Ticks), kvp.Value.Count))
            .ToArray();

    private readonly record struct Entry(long Ticks, int Count);
}
