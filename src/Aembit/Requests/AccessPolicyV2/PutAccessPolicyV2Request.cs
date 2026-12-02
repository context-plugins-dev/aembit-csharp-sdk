using Aembit.Models;

namespace Aembit.Requests.AccessPolicyV2;

/// <summary>
/// The inputs of the PutAccessPolicyV2 operation.
/// </summary>
public sealed record PutAccessPolicyV2Request
{
    /// <summary>
    /// CreatePolicyDTO
    /// </summary>
    public CreatePolicyDto? Body { get; init; }
}
