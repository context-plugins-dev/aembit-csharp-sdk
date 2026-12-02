using System;

namespace Aembit.Requests.WorkloadEvent;

/// <summary>
/// The inputs of the GetWorkloadEvent operation.
/// </summary>
public sealed record GetWorkloadEventRequest
{
    /// <summary>
    /// ID of Workload Event
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }
}
