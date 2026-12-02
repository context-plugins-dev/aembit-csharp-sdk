using System;

namespace Aembit.Requests.CredentialProviderV2;

/// <summary>
/// The inputs of the GetCredentialProviderVerificationV2 operation.
/// </summary>
public sealed record GetCredentialProviderVerificationV2Request
{
    /// <summary>
    /// ID of Credential Provider
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }
}
