using System;

namespace Aembit.Requests.DiscoveryIntegration;

/// <summary>
/// The inputs of the DeleteDiscoveryIntegration operation.
/// </summary>
public sealed record DeleteDiscoveryIntegrationRequest
{
    /// <summary>
    /// ID of Integration
    /// </summary>
    public required Guid Id { get; init; }
}
