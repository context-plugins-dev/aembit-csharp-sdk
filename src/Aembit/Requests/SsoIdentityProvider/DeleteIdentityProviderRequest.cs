using System;

namespace Aembit.Requests.SsoIdentityProvider;

/// <summary>
/// The inputs of the DeleteIdentityProvider operation.
/// </summary>
public sealed record DeleteIdentityProviderRequest
{
    /// <summary>
    /// ID of SSO Identity Provider
    /// </summary>
    public required Guid Id { get; init; }
}
