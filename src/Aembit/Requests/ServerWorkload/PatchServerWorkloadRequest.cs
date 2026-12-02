using System;
using Aembit.Models;

namespace Aembit.Requests.ServerWorkload;

/// <summary>
/// The inputs of the PatchServerWorkload operation.
/// </summary>
public sealed record PatchServerWorkloadRequest
{
    /// <summary>
    /// ID of Server Workload
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// EntityPatchDTO
    /// </summary>
    public EntityPatchDto? Body { get; init; }
}
