using Aembit.Models;

namespace Aembit.Requests.AccessPolicyV2;

/// <summary>
/// The inputs of the PostAccessPolicyV2 operation.
/// </summary>
public sealed record PostAccessPolicyV2Request
{
    /// <summary>
    /// CreatePolicyDTO
    /// </summary>
    public CreatePolicyDto? Body { get; init; }
}
