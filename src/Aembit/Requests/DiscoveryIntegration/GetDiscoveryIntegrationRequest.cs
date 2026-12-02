using System;

namespace Aembit.Requests.DiscoveryIntegration;

/// <summary>
/// The inputs of the GetDiscoveryIntegration operation.
/// </summary>
public sealed record GetDiscoveryIntegrationRequest
{
    /// <summary>
    /// ID of Integration
    /// </summary>
    public required Guid Id { get; init; }
}
