using System;
using Aembit.Models.AnyOf;

namespace Aembit.Requests.AccessConditionV2;

/// <summary>
/// The inputs of the PostAccessCondition2 operation.
/// </summary>
public sealed record PostAccessCondition2Request
{
    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// AccessConditionV2DTO
    /// </summary>
    public ApiV2AccessConditionsRequest? Body { get; init; }
}
