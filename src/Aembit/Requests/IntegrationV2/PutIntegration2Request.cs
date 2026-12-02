using System;
using Aembit.Models.AnyOf;

namespace Aembit.Requests.IntegrationV2;

/// <summary>
/// The inputs of the PutIntegration2 operation.
/// </summary>
public sealed record PutIntegration2Request
{
    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// IntegrationV2DTO
    /// </summary>
    public ApiV2IntegrationsRequest? Body { get; init; }
}
