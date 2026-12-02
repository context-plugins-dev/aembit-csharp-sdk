namespace Aembit.Requests.ResourceSet;

/// <summary>
/// The inputs of the GetResourceSets operation.
/// </summary>
public sealed record GetResourceSetsRequest
{
    public int Page { get; init; } = 1;

    public int PerPage { get; init; } = 100;

    public string Filter { get; init; } = "";

    public string Order { get; init; } = "";

    public string GroupBy { get; init; } = "";
}
