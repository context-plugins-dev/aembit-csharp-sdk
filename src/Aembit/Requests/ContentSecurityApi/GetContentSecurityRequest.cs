using System;

namespace Aembit.Requests.ContentSecurityApi;

/// <summary>
/// The inputs of the GetContentSecurity operation.
/// </summary>
public sealed record GetContentSecurityRequest
{
    /// <summary>
    /// ID of Content Security
    /// </summary>
    public required Guid Id { get; init; }
}
