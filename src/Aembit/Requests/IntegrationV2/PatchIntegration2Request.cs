using System;
using Aembit.Models;

namespace Aembit.Requests.IntegrationV2;

/// <summary>
/// The inputs of the PatchIntegration2 operation.
/// </summary>
public sealed record PatchIntegration2Request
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
