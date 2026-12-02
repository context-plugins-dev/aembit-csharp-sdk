using System;
using Aembit.Models;

namespace Aembit.Requests.AccessPolicyV2;

/// <summary>
/// The inputs of the PatchAccessPolicyV2 operation.
/// </summary>
public sealed record PatchAccessPolicyV2Request
{
    /// <summary>
    /// ID of Access Policy
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// PatchPolicyV2DTO
    /// </summary>
    public PatchPolicyV2Dto? Body { get; init; }
}
