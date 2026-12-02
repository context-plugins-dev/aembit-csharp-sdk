using System;

namespace Aembit.Requests.AccessPolicyV2;

/// <summary>
/// The inputs of the GetAccessPolicyNotesV2 operation.
/// </summary>
public sealed record GetAccessPolicyNotesV2Request
{
    /// <summary>
    /// ID of Access Policy
    /// </summary>
    public required Guid Id { get; init; }
}
