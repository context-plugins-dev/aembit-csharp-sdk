using System;

namespace Aembit.Requests.ServerWorkload;

/// <summary>
/// The inputs of the DeleteServerWorkload operation.
/// </summary>
public sealed record DeleteServerWorkloadRequest
{
    /// <summary>
    /// ID of Server Workload
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }
}
