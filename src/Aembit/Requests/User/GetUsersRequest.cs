namespace Aembit.Requests.User;

/// <summary>
/// The inputs of the GetUsers operation.
/// </summary>
public sealed record GetUsersRequest
{
    public int Page { get; init; } = 1;

    public int PerPage { get; init; } = 100;

    public string Filter { get; init; } = "";

    public string Order { get; init; } = "";

    public string GroupBy { get; init; } = "";
}
