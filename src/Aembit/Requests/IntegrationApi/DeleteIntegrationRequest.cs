using System;

namespace Aembit.Requests.IntegrationApi;

/// <summary>
/// The inputs of the DeleteIntegration operation.
/// </summary>
public sealed record DeleteIntegrationRequest
{
    /// <summary>
    /// ID of Integration
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }
}
