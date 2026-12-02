using System;

namespace Aembit.Requests.ClientWorkload;

/// <summary>
/// The inputs of the GetClientWorkloads operation.
/// </summary>
public sealed record GetClientWorkloadsRequest
{
    public int Page { get; init; } = 1;

    public int PerPage { get; init; } = 100;

    public string Filter { get; init; } = "";

    public string Order { get; init; } = "";

    public string GroupBy { get; init; } = "";

    public Guid? XAembitResourceSet { get; init; }
}
