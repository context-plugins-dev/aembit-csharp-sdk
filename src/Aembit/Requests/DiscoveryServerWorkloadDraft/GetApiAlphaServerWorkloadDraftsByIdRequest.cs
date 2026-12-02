using System;

namespace Aembit.Requests.DiscoveryServerWorkloadDraft;

/// <summary>
/// The inputs of the GetApiAlphaServerWorkloadDraftsById operation.
/// </summary>
public sealed record GetApiAlphaServerWorkloadDraftsByIdRequest
{
    public required Guid Id { get; init; }
}
