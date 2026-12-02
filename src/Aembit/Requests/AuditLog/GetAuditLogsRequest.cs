using System;

namespace Aembit.Requests.AuditLog;

/// <summary>
/// The inputs of the GetAuditLogs operation.
/// </summary>
public sealed record GetAuditLogsRequest
{
    public int Page { get; init; } = 1;

    public int PerPage { get; init; } = 100;

    public string Order { get; init; } = "";

    public string Search { get; init; } = "";

    public long SpanLastMinutes { get; init; } = 0L;

    public int SpanLastDays { get; init; } = 30;

    public DateTimeOffset? StartDate { get; init; }

    public DateTimeOffset? EndDate { get; init; }

    public string Category { get; init; } = "";

    public string Severity { get; init; } = "";

    public Guid? XAembitResourceSet { get; init; }
}
