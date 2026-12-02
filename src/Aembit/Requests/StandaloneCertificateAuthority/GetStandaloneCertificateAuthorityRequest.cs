using System;

namespace Aembit.Requests.StandaloneCertificateAuthority;

/// <summary>
/// The inputs of the GetStandaloneCertificateAuthority operation.
/// </summary>
public sealed record GetStandaloneCertificateAuthorityRequest
{
    /// <summary>
    /// ID of Standalone Certificate Authority
    /// </summary>
    public required Guid Id { get; init; }
}
