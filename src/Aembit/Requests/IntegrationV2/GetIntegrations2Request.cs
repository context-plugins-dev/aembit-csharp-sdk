using System;

namespace Aembit.Requests.IntegrationV2;

/// <summary>
/// The inputs of the GetIntegrations2 operation.
/// </summary>
public sealed record GetIntegrations2Request
{
    public int Page { get; init; } = 1;

    public int PerPage { get; init; } = 100;

    public string Filter { get; init; } = "";

    public string Order { get; init; } = "";

    public Guid? XAembitResourceSet { get; init; }
}
