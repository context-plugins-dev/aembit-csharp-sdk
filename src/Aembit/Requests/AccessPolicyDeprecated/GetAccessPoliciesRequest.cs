using System;

namespace Aembit.Requests.AccessPolicyDeprecated;

/// <summary>
/// The inputs of the GetAccessPolicies operation.
/// </summary>
public sealed record GetAccessPoliciesRequest
{
    public int Page { get; init; } = 1;

    public int PerPage { get; init; } = 100;

    /// <summary>
    /// Filter returned access policies using either a string or a key:value combination
    /// </summary>
    public string Filter { get; init; } = "";

    public string Order { get; init; } = "";

    public string GroupBy { get; init; } = "";

    public Guid? XAembitResourceSet { get; init; }
}
