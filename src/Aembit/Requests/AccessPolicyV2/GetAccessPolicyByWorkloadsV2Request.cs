using System;

namespace Aembit.Requests.AccessPolicyV2;

/// <summary>
/// The inputs of the GetAccessPolicyByWorkloadsV2 operation.
/// </summary>
public sealed record GetAccessPolicyByWorkloadsV2Request
{
    /// <summary>
    /// ID of Client Workload
    /// </summary>
    public required Guid ClientWorkloadId { get; init; }

    /// <summary>
    /// ID of Server Workload
    /// </summary>
    public required Guid ServerWorkloadId { get; init; }
}
