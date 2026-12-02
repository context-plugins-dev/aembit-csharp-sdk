using System;

namespace Aembit.Requests.CredentialProviderIntegration;

/// <summary>
/// The inputs of the GetCredentialProviderIntegration operation.
/// </summary>
public sealed record GetCredentialProviderIntegrationRequest
{
    /// <summary>
    /// ID of Credential Provider Integration
    /// </summary>
    public required Guid Id { get; init; }
}
