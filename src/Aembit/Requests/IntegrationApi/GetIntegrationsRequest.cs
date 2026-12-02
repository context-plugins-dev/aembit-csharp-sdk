using System;

namespace Aembit.Requests.IntegrationApi;

/// <summary>
/// The inputs of the GetIntegrations operation.
/// </summary>
public sealed record GetIntegrationsRequest
{
    public int Page { get; init; } = 1;

    public int PerPage { get; init; } = 100;

    public string Filter { get; init; } = "";

    public string Order { get; init; } = "";

    public Guid? XAembitResourceSet { get; init; }
}
