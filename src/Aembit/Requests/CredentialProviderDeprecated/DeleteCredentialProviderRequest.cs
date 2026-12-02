using System;

namespace Aembit.Requests.CredentialProviderDeprecated;

/// <summary>
/// The inputs of the DeleteCredentialProvider operation.
/// </summary>
public sealed record DeleteCredentialProviderRequest
{
    /// <summary>
    /// ID of Credential Provider
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }
}
