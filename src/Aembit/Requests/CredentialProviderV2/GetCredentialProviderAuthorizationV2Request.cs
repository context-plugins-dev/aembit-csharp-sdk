using System;

namespace Aembit.Requests.CredentialProviderV2;

/// <summary>
/// The inputs of the GetCredentialProviderAuthorizationV2 operation.
/// </summary>
public sealed record GetCredentialProviderAuthorizationV2Request
{
    /// <summary>
    /// ID of Credential Provider
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }
}
