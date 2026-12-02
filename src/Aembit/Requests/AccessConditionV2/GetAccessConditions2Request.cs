using System;

namespace Aembit.Requests.AccessConditionV2;

/// <summary>
/// The inputs of the GetAccessConditions2 operation.
/// </summary>
public sealed record GetAccessConditions2Request
{
    public int Page { get; init; } = 1;

    public int PerPage { get; init; } = 100;

    public string Filter { get; init; } = "";

    public string Order { get; init; } = "";

    public string GroupBy { get; init; } = "";

    public Guid? XAembitResourceSet { get; init; }
}
