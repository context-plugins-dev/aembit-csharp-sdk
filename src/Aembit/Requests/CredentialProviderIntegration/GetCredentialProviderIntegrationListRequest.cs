using Aembit.Models.Enums;

namespace Aembit.Requests.CredentialProviderIntegration;

/// <summary>
/// The inputs of the GetCredentialProviderIntegrationList operation.
/// </summary>
public sealed record GetCredentialProviderIntegrationListRequest
{
    /// <summary>
    /// Type of Credential Provider Integration
    /// </summary>
    public required CredentialProviderIntegrationType Type { get; init; }
}
