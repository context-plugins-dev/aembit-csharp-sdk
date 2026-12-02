using Aembit.Models.AnyOf;

namespace Aembit.Requests.SsoIdentityProvider;

/// <summary>
/// The inputs of the PostIdentityProvider operation.
/// </summary>
public sealed record PostIdentityProviderRequest
{
    /// <summary>
    /// SSOIdentityProviderDTO
    /// </summary>
    public ApiV1SsoIdpsRequest? Body { get; init; }
}
