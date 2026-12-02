using Aembit.Models.AnyOf;

namespace Aembit.Requests.ContentSecurityApi;

/// <summary>
/// The inputs of the PutContentSecurity operation.
/// </summary>
public sealed record PutContentSecurityRequest
{
    /// <summary>
    /// ContentSecurityDTO
    /// </summary>
    public ApiV1ContentSecurityRequest? Body { get; init; }
}
