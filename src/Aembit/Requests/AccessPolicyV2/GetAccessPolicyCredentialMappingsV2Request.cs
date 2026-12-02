using System;

namespace Aembit.Requests.AccessPolicyV2;

/// <summary>
/// The inputs of the GetAccessPolicyCredentialMappingsV2 operation.
/// </summary>
public sealed record GetAccessPolicyCredentialMappingsV2Request
{
    /// <summary>
    /// ID of Access Policy
    /// </summary>
    public required Guid Id { get; init; }
}
