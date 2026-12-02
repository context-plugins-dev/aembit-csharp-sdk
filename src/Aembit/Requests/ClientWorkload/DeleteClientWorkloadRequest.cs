using System;

namespace Aembit.Requests.ClientWorkload;

/// <summary>
/// The inputs of the DeleteClientWorkload operation.
/// </summary>
public sealed record DeleteClientWorkloadRequest
{
    /// <summary>
    /// ID of Client Workload
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }
}
