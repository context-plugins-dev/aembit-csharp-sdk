using System;
using Aembit.Models;

namespace Aembit.Requests.AccessConditionApi;

/// <summary>
/// The inputs of the PutAccessCondition operation.
/// </summary>
public sealed record PutAccessConditionRequest
{
    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// AccessConditionDTO
    /// </summary>
    public AccessConditionDto? Body { get; init; }
}
