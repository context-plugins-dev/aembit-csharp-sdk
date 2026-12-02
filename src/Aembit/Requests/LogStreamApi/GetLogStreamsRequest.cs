namespace Aembit.Requests.LogStreamApi;

/// <summary>
/// The inputs of the GetLogStreams operation.
/// </summary>
public sealed record GetLogStreamsRequest
{
    public int Page { get; init; } = 1;

    public int PerPage { get; init; } = 100;

    public string Filter { get; init; } = "";

    public string Order { get; init; } = "";
}
