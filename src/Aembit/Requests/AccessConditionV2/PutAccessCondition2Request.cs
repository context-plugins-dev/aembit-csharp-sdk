using System;
using Aembit.Models.AnyOf;

namespace Aembit.Requests.AccessConditionV2;

/// <summary>
/// The inputs of the PutAccessCondition2 operation.
/// </summary>
public sealed record PutAccessCondition2Request
{
    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// AccessConditionDTO
    /// </summary>
    public ApiV2AccessConditionsRequest? Body { get; init; }
}
