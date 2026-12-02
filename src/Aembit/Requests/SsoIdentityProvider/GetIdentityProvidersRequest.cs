namespace Aembit.Requests.SsoIdentityProvider;

/// <summary>
/// The inputs of the GetIdentityProviders operation.
/// </summary>
public sealed record GetIdentityProvidersRequest
{
    public int Page { get; init; } = 1;

    public int PerPage { get; init; } = 100;

    public string Filter { get; init; } = "";

    public string Order { get; init; } = "";

    public string GroupBy { get; init; } = "";
}
