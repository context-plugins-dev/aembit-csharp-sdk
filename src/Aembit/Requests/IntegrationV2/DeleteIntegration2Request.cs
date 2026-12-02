using System;

namespace Aembit.Requests.IntegrationV2;

/// <summary>
/// The inputs of the DeleteIntegration2 operation.
/// </summary>
public sealed record DeleteIntegration2Request
{
    /// <summary>
    /// ID of Integration
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }
}
