using System;

namespace Aembit.Requests.AccessConditionV2;

/// <summary>
/// The inputs of the DeleteAccessCondition2 operation.
/// </summary>
public sealed record DeleteAccessCondition2Request
{
    /// <summary>
    /// ID of Access Condition
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }
}
