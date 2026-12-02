using System;
using Aembit.Models;

namespace Aembit.Requests.DiscoveryIntegration;

/// <summary>
/// The inputs of the PatchDiscoveryIntegration operation.
/// </summary>
public sealed record PatchDiscoveryIntegrationRequest
{
    /// <summary>
    /// ID of Integration
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// DiscoveryIntegrationPatchDTO
    /// </summary>
    public DiscoveryIntegrationPatchDto? Body { get; init; }
}
