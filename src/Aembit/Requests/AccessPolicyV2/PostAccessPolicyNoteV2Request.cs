using System;
using Aembit.Models;

namespace Aembit.Requests.AccessPolicyV2;

/// <summary>
/// The inputs of the PostAccessPolicyNoteV2 operation.
/// </summary>
public sealed record PostAccessPolicyNoteV2Request
{
    /// <summary>
    /// ID of Access Policy
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// PolicyNoteDTO
    /// </summary>
    public PolicyNoteDto? Body { get; init; }
}
