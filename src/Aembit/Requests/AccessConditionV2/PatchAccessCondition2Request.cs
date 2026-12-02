using System;
using Aembit.Models;

namespace Aembit.Requests.AccessConditionV2;

/// <summary>
/// The inputs of the PatchAccessCondition2 operation.
/// </summary>
public sealed record PatchAccessCondition2Request
{
    /// <summary>
    /// ID of Access Condition
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// AccessConditionPatchDTO
    /// </summary>
    public AccessConditionPatchDto? Body { get; init; }
}
