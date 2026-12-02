namespace Aembit.Requests.AgentController;

/// <summary>
/// The inputs of the GetAgentControllers operation.
/// </summary>
public sealed record GetAgentControllersRequest
{
    public int Page { get; init; } = 1;

    public int PerPage { get; init; } = 100;

    public string Filter { get; init; } = "";

    public string Order { get; init; } = "";

    public string GroupBy { get; init; } = "";

    public bool CheckTlsType { get; init; } = false;
}
