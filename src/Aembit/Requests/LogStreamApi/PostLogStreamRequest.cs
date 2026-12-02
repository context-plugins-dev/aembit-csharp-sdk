using Aembit.Models.AnyOf;

namespace Aembit.Requests.LogStreamApi;

/// <summary>
/// The inputs of the PostLogStream operation.
/// </summary>
public sealed record PostLogStreamRequest
{
    /// <summary>
    /// LogStreamDTO
    /// </summary>
    public ApiV1LogStreamsRequest? Body { get; init; }
}
