using System;
using Aembit.Models;

namespace Aembit.Requests.IntegrationApi;

/// <summary>
/// The inputs of the PutIntegration operation.
/// </summary>
public sealed record PutIntegrationRequest
{
    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// IntegrationDTO
    /// </summary>
    public IntegrationDto? Body { get; init; }
}
