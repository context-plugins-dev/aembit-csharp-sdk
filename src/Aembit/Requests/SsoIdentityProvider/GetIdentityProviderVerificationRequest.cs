using System;

namespace Aembit.Requests.SsoIdentityProvider;

/// <summary>
/// The inputs of the GetIdentityProviderVerification operation.
/// </summary>
public sealed record GetIdentityProviderVerificationRequest
{
    /// <summary>
    /// ID of SSO Identity Provider
    /// </summary>
    public required Guid Id { get; init; }
}
