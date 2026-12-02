using System;

namespace Aembit.Requests.CredentialProviderV2;

/// <summary>
/// The inputs of the GetCredentialProvidersV2 operation.
/// </summary>
public sealed record GetCredentialProvidersV2Request
{
    public int Page { get; init; } = 1;

    public int PerPage { get; init; } = 100;

    public string Filter { get; init; } = "";

    public string Order { get; init; } = "";

    public string GroupBy { get; init; } = "";

    public Guid? XAembitResourceSet { get; init; }
}
