using Aembit.Models;

namespace Aembit.Requests.MfaSignOnPolicy;

/// <summary>
/// The inputs of the PutMfaSignonPolicy operation.
/// </summary>
public sealed record PutMfaSignonPolicyRequest
{
    /// <summary>
    /// MFASignInPolicyDTO
    /// </summary>
    public MfaSignInPolicyDto? Body { get; init; }
}
