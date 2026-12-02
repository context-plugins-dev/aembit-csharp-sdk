using System;

namespace Aembit.Requests.AccessPolicyV2;

/// <summary>
/// The inputs of the DeleteAccessPolicyV2 operation.
/// </summary>
public sealed record DeleteAccessPolicyV2Request
{
    /// <summary>
    /// ID of Access Policy
    /// </summary>
    public required Guid Id { get; init; }
}
