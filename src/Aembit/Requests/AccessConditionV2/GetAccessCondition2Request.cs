using System;

namespace Aembit.Requests.AccessConditionV2;

/// <summary>
/// The inputs of the GetAccessCondition2 operation.
/// </summary>
public sealed record GetAccessCondition2Request
{
    /// <summary>
    /// ID of Access Condition
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }
}
