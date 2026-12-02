using System;

namespace Aembit.Requests.ServerWorkload;

/// <summary>
/// The inputs of the GetServerWorkload operation.
/// </summary>
public sealed record GetServerWorkloadRequest
{
    /// <summary>
    /// ID of Server Workload
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }
}
