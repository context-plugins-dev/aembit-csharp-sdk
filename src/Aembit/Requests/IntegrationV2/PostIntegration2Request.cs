using System;
using Aembit.Models.AnyOf;

namespace Aembit.Requests.IntegrationV2;

/// <summary>
/// The inputs of the PostIntegration2 operation.
/// </summary>
public sealed record PostIntegration2Request
{
    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// IntegrationV2DTO
    /// </summary>
    public ApiV2IntegrationsRequest? Body { get; init; }
}
