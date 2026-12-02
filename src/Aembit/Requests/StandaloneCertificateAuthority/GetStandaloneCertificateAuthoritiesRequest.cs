namespace Aembit.Requests.StandaloneCertificateAuthority;

/// <summary>
/// The inputs of the GetStandaloneCertificateAuthorities operation.
/// </summary>
public sealed record GetStandaloneCertificateAuthoritiesRequest
{
    public int Page { get; init; } = 1;

    public int PerPage { get; init; } = 100;

    public string Filter { get; init; } = "";

    public string Order { get; init; } = "";

    public string GroupBy { get; init; } = "";
}
