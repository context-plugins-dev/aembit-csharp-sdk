using System;
using Aembit.Models;

namespace Aembit.Requests.ContentSecurityApi;

/// <summary>
/// The inputs of the PatchContentSecurity operation.
/// </summary>
public sealed record PatchContentSecurityRequest
{
    /// <summary>
    /// ID of Content Security
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// ContentSecurityPatchDTO
    /// </summary>
    public ContentSecurityPatchDto? Body { get; init; }
}
