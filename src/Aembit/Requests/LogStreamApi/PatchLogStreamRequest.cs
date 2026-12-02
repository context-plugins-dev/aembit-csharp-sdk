using System;
using Aembit.Models;

namespace Aembit.Requests.LogStreamApi;

/// <summary>
/// The inputs of the PatchLogStream operation.
/// </summary>
public sealed record PatchLogStreamRequest
{
    /// <summary>
    /// ID of Log Stream
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// LogStreamPatchDTO
    /// </summary>
    public LogStreamPatchDto? Body { get; init; }
}
