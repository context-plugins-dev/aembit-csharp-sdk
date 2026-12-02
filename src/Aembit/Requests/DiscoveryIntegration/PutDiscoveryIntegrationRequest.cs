using Aembit.Models;

namespace Aembit.Requests.DiscoveryIntegration;

/// <summary>
/// The inputs of the PutDiscoveryIntegration operation.
/// </summary>
public sealed record PutDiscoveryIntegrationRequest
{
    /// <summary>
    /// DiscoveryIntegrationDTO
    /// </summary>
    public DiscoveryIntegrationDto? Body { get; init; }
}
