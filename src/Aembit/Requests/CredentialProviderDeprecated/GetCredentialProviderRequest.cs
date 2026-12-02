using System;

namespace Aembit.Requests.CredentialProviderDeprecated;

/// <summary>
/// The inputs of the GetCredentialProvider operation.
/// </summary>
public sealed record GetCredentialProviderRequest
{
    /// <summary>
    /// ID of Credential Provider
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }
}
