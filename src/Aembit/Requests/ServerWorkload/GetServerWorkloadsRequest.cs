using System;

namespace Aembit.Requests.ServerWorkload;

/// <summary>
/// The inputs of the GetServerWorkloads operation.
/// </summary>
public sealed record GetServerWorkloadsRequest
{
    public int Page { get; init; } = 1;

    public int PerPage { get; init; } = 100;

    public string Filter { get; init; } = "";

    public string Order { get; init; } = "";

    public string GroupBy { get; init; } = "";

    public Guid? XAembitResourceSet { get; init; }
}
