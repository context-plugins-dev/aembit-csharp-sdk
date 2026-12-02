using System;

namespace Aembit.Requests.AccessAuthorizationEvent;

/// <summary>
/// The inputs of the GetAccessAuthorizationEvents operation.
/// </summary>
public sealed record GetAccessAuthorizationEventsRequest
{
    public int Page { get; init; } = 1;

    public int PerPage { get; init; } = 100;

    public string Order { get; init; } = "";

    public string Search { get; init; } = "";

    public long SpanLastMinutes { get; init; } = 0L;

    public int SpanLastHours { get; init; } = 24;

    public DateTimeOffset? StartDate { get; init; }

    public DateTimeOffset? EndDate { get; init; }

    public string Severity { get; init; } = "";

    public string EventType { get; init; } = "";

    public Guid? XAembitResourceSet { get; init; }
}
