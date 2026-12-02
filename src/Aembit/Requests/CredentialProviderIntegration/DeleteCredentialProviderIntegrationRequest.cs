using System;

namespace Aembit.Requests.CredentialProviderIntegration;

/// <summary>
/// The inputs of the DeleteCredentialProviderIntegration operation.
/// </summary>
public sealed record DeleteCredentialProviderIntegrationRequest
{
    /// <summary>
    /// ID of Credential Provider Integration
    /// </summary>
    public required Guid Id { get; init; }
}
