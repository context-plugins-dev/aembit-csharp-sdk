using Aembit.Models;

namespace Aembit.Requests.DiscoveryIntegration;

/// <summary>
/// The inputs of the PostDiscoveryIntegration operation.
/// </summary>
public sealed record PostDiscoveryIntegrationRequest
{
    /// <summary>
    /// DiscoveryIntegrationDTO
    /// </summary>
    public DiscoveryIntegrationDto? Body { get; init; }
}
