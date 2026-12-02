using System;

namespace Aembit.Requests.CredentialProviderDeprecated;

/// <summary>
/// The inputs of the GetCredentialProviderAuthorization operation.
/// </summary>
public sealed record GetCredentialProviderAuthorizationRequest
{
    /// <summary>
    /// ID of Credential Provider
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }
}
