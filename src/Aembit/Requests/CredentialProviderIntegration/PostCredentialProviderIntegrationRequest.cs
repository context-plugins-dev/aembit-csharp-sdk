using Aembit.Models.AnyOf;

namespace Aembit.Requests.CredentialProviderIntegration;

/// <summary>
/// The inputs of the PostCredentialProviderIntegration operation.
/// </summary>
public sealed record PostCredentialProviderIntegrationRequest
{
    /// <summary>
    /// CredentialProviderIntegrationDTO
    /// </summary>
    public ApiV1CredentialIntegrationsRequest? Body { get; init; }
}
