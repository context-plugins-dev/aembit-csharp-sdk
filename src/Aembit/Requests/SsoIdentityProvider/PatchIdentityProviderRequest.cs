using System;
using Aembit.Models;

namespace Aembit.Requests.SsoIdentityProvider;

/// <summary>
/// The inputs of the PatchIdentityProvider operation.
/// </summary>
public sealed record PatchIdentityProviderRequest
{
    /// <summary>
    /// ID of SSO Identity Provider
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// SSOIdentityProviderPatchDTO
    /// </summary>
    public SsoIdentityProviderPatchDto? Body { get; init; }
}
