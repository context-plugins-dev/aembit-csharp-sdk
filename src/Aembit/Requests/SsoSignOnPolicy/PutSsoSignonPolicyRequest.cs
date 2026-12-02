using Aembit.Models;

namespace Aembit.Requests.SsoSignOnPolicy;

/// <summary>
/// The inputs of the PutSsoSignonPolicy operation.
/// </summary>
public sealed record PutSsoSignonPolicyRequest
{
    /// <summary>
    /// SSOSignInPolicyDTO
    /// </summary>
    public SsoSignInPolicyDto? Body { get; init; }
}
