using Aembit.Models.AnyOf;

namespace Aembit.Requests.CredentialProviderIntegration;

/// <summary>
/// The inputs of the PutCredentialProviderIntegration operation.
/// </summary>
public sealed record PutCredentialProviderIntegrationRequest
{
    /// <summary>
    /// CredentialProviderIntegrationDTO
    /// </summary>
    public ApiV1CredentialIntegrationsRequest? Body { get; init; }
}
