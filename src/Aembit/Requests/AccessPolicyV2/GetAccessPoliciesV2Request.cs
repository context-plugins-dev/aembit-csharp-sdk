namespace Aembit.Requests.AccessPolicyV2;

/// <summary>
/// The inputs of the GetAccessPoliciesV2 operation.
/// </summary>
public sealed record GetAccessPoliciesV2Request
{
    public int Page { get; init; } = 1;

    public int PerPage { get; init; } = 100;

    /// <summary>
    /// Filter returned access policies using either a string or a key:value combination
    /// </summary>
    public string Filter { get; init; } = "";

    public string Order { get; init; } = "ModifiedAt desc";

    public string GroupBy { get; init; } = "";

    public string Query { get; init; } = "";
}
