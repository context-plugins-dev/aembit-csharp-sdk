using System;

namespace Aembit.Requests.CredentialProviderDeprecated;

/// <summary>
/// The inputs of the GetCredentialProviders operation.
/// </summary>
public sealed record GetCredentialProvidersRequest
{
    public int Page { get; init; } = 1;

    public int PerPage { get; init; } = 100;

    public string Filter { get; init; } = "";

    public string Order { get; init; } = "";

    public string GroupBy { get; init; } = "";

    public Guid? XAembitResourceSet { get; init; }
}
