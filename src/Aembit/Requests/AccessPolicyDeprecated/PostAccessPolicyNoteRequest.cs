using System;
using Aembit.Models;

namespace Aembit.Requests.AccessPolicyDeprecated;

/// <summary>
/// The inputs of the PostAccessPolicyNote operation.
/// </summary>
public sealed record PostAccessPolicyNoteRequest
{
    /// <summary>
    /// ID of Access Policy
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// PolicyNoteDTO
    /// </summary>
    public PolicyNoteDto? Body { get; init; }
}
