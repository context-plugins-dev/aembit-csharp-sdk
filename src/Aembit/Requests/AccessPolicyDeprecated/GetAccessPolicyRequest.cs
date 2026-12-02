using System;

namespace Aembit.Requests.AccessPolicyDeprecated;

/// <summary>
/// The inputs of the GetAccessPolicy operation.
/// </summary>
public sealed record GetAccessPolicyRequest
{
    /// <summary>
    /// ID of Access Policy
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }
}
