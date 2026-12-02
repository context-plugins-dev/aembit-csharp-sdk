using System;
using Aembit.Models;

namespace Aembit.Requests.AccessConditionApi;

/// <summary>
/// The inputs of the PostAccessCondition operation.
/// </summary>
public sealed record PostAccessConditionRequest
{
    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// AccessConditionDTO
    /// </summary>
    public AccessConditionDto? Body { get; init; }
}
