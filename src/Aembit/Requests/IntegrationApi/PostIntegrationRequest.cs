using System;
using Aembit.Models;

namespace Aembit.Requests.IntegrationApi;

/// <summary>
/// The inputs of the PostIntegration operation.
/// </summary>
public sealed record PostIntegrationRequest
{
    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// IntegrationDTO
    /// </summary>
    public IntegrationDto? Body { get; init; }
}
