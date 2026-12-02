using System;
using Aembit.Models;

namespace Aembit.Requests.AccessPolicyDeprecated;

/// <summary>
/// The inputs of the PatchAccessPolicy operation.
/// </summary>
public sealed record PatchAccessPolicyRequest
{
    /// <summary>
    /// ID of Access Policy
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// PolicyPatchDTO
    /// </summary>
    public PolicyPatchDto? Body { get; init; }
}
