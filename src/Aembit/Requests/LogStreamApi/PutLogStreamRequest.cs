using Aembit.Models.AnyOf;

namespace Aembit.Requests.LogStreamApi;

/// <summary>
/// The inputs of the PutLogStream operation.
/// </summary>
public sealed record PutLogStreamRequest
{
    /// <summary>
    /// LogStreamDTO
    /// </summary>
    public ApiV1LogStreamsRequest? Body { get; init; }
}
