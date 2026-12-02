using Aembit.Models.AnyOf;

namespace Aembit.Requests.SsoIdentityProvider;

/// <summary>
/// The inputs of the PutIdentityProvider operation.
/// </summary>
public sealed record PutIdentityProviderRequest
{
    /// <summary>
    /// SSOIdentityProviderDTO
    /// </summary>
    public ApiV1SsoIdpsRequest? Body { get; init; }
}
