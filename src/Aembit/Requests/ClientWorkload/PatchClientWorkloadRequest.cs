using System;
using Aembit.Models;

namespace Aembit.Requests.ClientWorkload;

/// <summary>
/// The inputs of the PatchClientWorkload operation.
/// </summary>
public sealed record PatchClientWorkloadRequest
{
    /// <summary>
    /// ID of Client Workload
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// ClientWorkloadPatchDTO
    /// </summary>
    public ClientWorkloadPatchDto? Body { get; init; }
}
