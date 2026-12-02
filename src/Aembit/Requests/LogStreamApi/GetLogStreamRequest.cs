using System;

namespace Aembit.Requests.LogStreamApi;

/// <summary>
/// The inputs of the GetLogStream operation.
/// </summary>
public sealed record GetLogStreamRequest
{
    /// <summary>
    /// ID of Log Stream
    /// </summary>
    public required Guid Id { get; init; }
}
