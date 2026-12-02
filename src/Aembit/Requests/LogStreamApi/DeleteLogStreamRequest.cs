using System;

namespace Aembit.Requests.LogStreamApi;

/// <summary>
/// The inputs of the DeleteLogStream operation.
/// </summary>
public sealed record DeleteLogStreamRequest
{
    /// <summary>
    /// ID of Log Stream
    /// </summary>
    public required Guid Id { get; init; }
}
