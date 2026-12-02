using System;

namespace Aembit.Requests.IntegrationApi;

/// <summary>
/// The inputs of the GetIntegration operation.
/// </summary>
public sealed record GetIntegrationRequest
{
    /// <summary>
    /// ID of Integration
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }
}
