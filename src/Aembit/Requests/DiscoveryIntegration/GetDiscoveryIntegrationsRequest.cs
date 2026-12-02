namespace Aembit.Requests.DiscoveryIntegration;

/// <summary>
/// The inputs of the GetDiscoveryIntegrations operation.
/// </summary>
public sealed record GetDiscoveryIntegrationsRequest
{
    public int Page { get; init; } = 1;

    public int PerPage { get; init; } = 100;

    public string Filter { get; init; } = "";

    public string Order { get; init; } = "";
}
