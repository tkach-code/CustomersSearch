using System.Diagnostics;
using System.Globalization;
using System.Text;
using Application.Abstractions.Instrumentation;

namespace Web.Api.Middleware;

public class RequestTimingMiddleware(RequestDelegate next)
{
    private const string ElapsedHeaderName = "X-Request-Elapsed";

    private const string TraceIdHeaderName = "X-Trace-Id";

    private const string ResponseTimeHeaderName = "X-Response-Time";

    private const string ServerTimingHeaderName = "Server-Timing";

    private const string InstanceHeaderName = "X-Instance-Id";

    private static readonly string InstanceId = Environment.MachineName;

    public async Task Invoke(HttpContext context)
    {
        long startTimestamp = Stopwatch.GetTimestamp();

        IRequestTimings timings = context.RequestServices.GetRequiredService<IRequestTimings>();

        context.Response.OnStarting(() =>
        {
            TimeSpan elapsed = Stopwatch.GetElapsedTime(startTimestamp);
            double totalMs = elapsed.TotalMilliseconds;

            IHeaderDictionary headers = context.Response.Headers;

            headers[ElapsedHeaderName] = FormatMs(totalMs) + "ms";

            headers[ResponseTimeHeaderName] =
                DateTimeOffset.UtcNow.ToString("O", CultureInfo.InvariantCulture);

            string? traceId = Activity.Current?.TraceId.ToString() ?? context.TraceIdentifier;
            headers[TraceIdHeaderName] = traceId;

            headers[InstanceHeaderName] = InstanceId;

            headers[ServerTimingHeaderName] = BuildServerTiming(totalMs, timings.Snapshot());

            return Task.CompletedTask;
        });

        await next.Invoke(context);
    }

    private static string BuildServerTiming(double totalMs, IReadOnlyCollection<RequestTiming> breakdown)
    {
        var builder = new StringBuilder();

        builder.Append("total;dur=").Append(FormatMs(totalMs)).Append(";desc=\"Total server time\"");

        foreach (RequestTiming timing in breakdown)
        {
            builder
                .Append(", ")
                .Append(Sanitize(timing.Category))
                .Append(";dur=").Append(FormatMs(timing.Duration.TotalMilliseconds))
                .Append(";desc=\"").Append(Sanitize(timing.Category))
                .Append(" (").Append(timing.Count.ToString(CultureInfo.InvariantCulture)).Append(")\"");
        }

        return builder.ToString();
    }

    private static string FormatMs(double milliseconds) =>
        milliseconds.ToString("F3", CultureInfo.InvariantCulture);

    private static string Sanitize(string name) =>
        new(name.Where(static c => char.IsLetterOrDigit(c) || c is '-' or '_').ToArray());
}
