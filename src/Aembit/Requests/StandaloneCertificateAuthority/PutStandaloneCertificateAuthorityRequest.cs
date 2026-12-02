using Aembit.Models;

namespace Aembit.Requests.StandaloneCertificateAuthority;

/// <summary>
/// The inputs of the PutStandaloneCertificateAuthority operation.
/// </summary>
public sealed record PutStandaloneCertificateAuthorityRequest
{
    /// <summary>
    /// StandaloneCertificateDTO
    /// </summary>
    public StandaloneCertificateRequestDto? Body { get; init; }
}
