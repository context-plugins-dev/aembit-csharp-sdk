using System;

namespace Aembit.Requests.AccessConditionApi;

/// <summary>
/// The inputs of the DeleteAccessCondition operation.
/// </summary>
public sealed record DeleteAccessConditionRequest
{
    /// <summary>
    /// ID of Access Condition
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }
}
