namespace Aembit.Requests.Role;

/// <summary>
/// The inputs of the GetRoles operation.
/// </summary>
public sealed record GetRolesRequest
{
    public int Page { get; init; } = 1;

    public int PerPage { get; init; } = 100;

    public string Filter { get; init; } = "";

    public string Order { get; init; } = "";

    public string GroupBy { get; init; } = "";
}
