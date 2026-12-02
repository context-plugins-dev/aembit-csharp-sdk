using System;

namespace Aembit.Requests.AccessPolicyDeprecated;

/// <summary>
/// The inputs of the GetAccessPolicyByWorkloads operation.
/// </summary>
public sealed record GetAccessPolicyByWorkloadsRequest
{
    /// <summary>
    /// ID of Client Workload
    /// </summary>
    public required Guid ClientWorkloadId { get; init; }

    /// <summary>
    /// ID of Server Workload
    /// </summary>
    public required Guid ServerWorkloadId { get; init; }

    public Guid? XAembitResourceSet { get; init; }
}
