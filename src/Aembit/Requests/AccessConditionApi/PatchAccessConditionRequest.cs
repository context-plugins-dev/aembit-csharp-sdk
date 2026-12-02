using System;
using Aembit.Models;

namespace Aembit.Requests.AccessConditionApi;

/// <summary>
/// The inputs of the PatchAccessCondition operation.
/// </summary>
public sealed record PatchAccessConditionRequest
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
