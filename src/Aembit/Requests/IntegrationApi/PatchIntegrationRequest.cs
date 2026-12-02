using System;
using Aembit.Models;

namespace Aembit.Requests.IntegrationApi;

/// <summary>
/// The inputs of the PatchIntegration operation.
/// </summary>
public sealed record PatchIntegrationRequest
{
    /// <summary>
    /// ID of Integration
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// IntegrationPatchDTO
    /// </summary>
    public IntegrationPatchDto? Body { get; init; }
}
