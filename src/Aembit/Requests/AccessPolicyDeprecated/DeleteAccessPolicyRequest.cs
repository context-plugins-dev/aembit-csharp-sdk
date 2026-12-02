using System;

namespace Aembit.Requests.AccessPolicyDeprecated;

/// <summary>
/// The inputs of the DeleteAccessPolicy operation.
/// </summary>
public sealed record DeleteAccessPolicyRequest
{
    /// <summary>
    /// ID of Access Policy
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }
}
