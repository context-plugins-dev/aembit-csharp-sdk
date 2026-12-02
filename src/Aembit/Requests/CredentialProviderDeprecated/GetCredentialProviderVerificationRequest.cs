using System;

namespace Aembit.Requests.CredentialProviderDeprecated;

/// <summary>
/// The inputs of the GetCredentialProviderVerification operation.
/// </summary>
public sealed record GetCredentialProviderVerificationRequest
{
    /// <summary>
    /// ID of Credential Provider
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }
}
