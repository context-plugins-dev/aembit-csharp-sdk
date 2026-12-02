using System;

namespace Aembit.Requests.SsoIdentityProvider;

/// <summary>
/// The inputs of the GetIdentityProvider operation.
/// </summary>
public sealed record GetIdentityProviderRequest
{
    /// <summary>
    /// ID of SSO Identity Provider
    /// </summary>
    public required Guid Id { get; init; }
}
