using System;
using System.Collections.Generic;

namespace Aembit.Requests.WorkloadEvent;

/// <summary>
/// The inputs of the GetWorkloadEvents operation.
/// </summary>
public sealed record GetWorkloadEventsRequest
{
    public int Page { get; init; } = 1;

    public int PerPage { get; init; } = 100;

    public string Order { get; init; } = "";

    public string Search { get; init; } = "";

    public int SpanLastMinutes { get; init; } = 0;

    public int SpanLastHours { get; init; } = 24;

    public DateTimeOffset? StartDate { get; init; }

    public DateTimeOffset? EndDate { get; init; }

    public string ApplicationProtocol { get; init; } = "";

    public string Severity { get; init; } = "";

    public IReadOnlyList<Guid>? SourceWorkload { get; init; }

    public IReadOnlyList<Guid>? TargetWorkload { get; init; }

    public string UserId { get; init; } = "";

    public Guid? XAembitResourceSet { get; init; }
}
