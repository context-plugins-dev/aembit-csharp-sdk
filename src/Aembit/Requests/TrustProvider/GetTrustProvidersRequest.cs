using System;

namespace Aembit.Requests.TrustProvider;

/// <summary>
/// The inputs of the GetTrustProviders operation.
/// </summary>
public sealed record GetTrustProvidersRequest
{
    public int Page { get; init; } = 1;

    public int PerPage { get; init; } = 100;

    public string Filter { get; init; } = "";

    public string Order { get; init; } = "";

    public string GroupBy { get; init; } = "";

    public bool? Active { get; init; }

    public Guid? XAembitResourceSet { get; init; }
}
