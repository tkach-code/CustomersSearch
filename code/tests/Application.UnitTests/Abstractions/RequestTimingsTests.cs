using Application.Abstractions.Instrumentation;

namespace Application.UnitTests.Abstractions;

public sealed class RequestTimingsTests
{
    [Fact]
    public void Snapshot_Should_BeEmpty_WhenNothingRecorded()
    {
        var timings = new RequestTimings();

        timings.Snapshot().ShouldBeEmpty();
    }

    [Fact]
    public void Add_Should_AccumulateDurationAndCount_PerCategory()
    {
        var timings = new RequestTimings();

        timings.Add("db", TimeSpan.FromMilliseconds(10));
        timings.Add("db", TimeSpan.FromMilliseconds(15));
        timings.Add("handler", TimeSpan.FromMilliseconds(40));

        IReadOnlyCollection<RequestTiming> snapshot = timings.Snapshot();

        RequestTiming db = snapshot.Single(s => s.Category == "db");
        db.Duration.ShouldBe(TimeSpan.FromMilliseconds(25));
        db.Count.ShouldBe(2);

        RequestTiming handler = snapshot.Single(s => s.Category == "handler");
        handler.Duration.ShouldBe(TimeSpan.FromMilliseconds(40));
        handler.Count.ShouldBe(1);
    }

    [Fact]
    public void Add_Should_BeThreadSafe_UnderConcurrentWrites()
    {
        var timings = new RequestTimings();

        Parallel.For(0, 1_000, _ => timings.Add("db", TimeSpan.FromMilliseconds(1)));

        RequestTiming db = timings.Snapshot().ShouldHaveSingleItem();
        db.Count.ShouldBe(1_000);
        db.Duration.ShouldBe(TimeSpan.FromMilliseconds(1_000));
    }
}
