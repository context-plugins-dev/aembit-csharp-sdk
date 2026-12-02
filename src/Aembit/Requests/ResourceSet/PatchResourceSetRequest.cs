using System;
using Aembit.Models;

namespace Aembit.Requests.ResourceSet;

/// <summary>
/// The inputs of the PatchResourceSet operation.
/// </summary>
public sealed record PatchResourceSetRequest
{
    /// <summary>
    /// ID of Resource Set
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// ResourceSetPatchDTO
    /// </summary>
    public ResourceSetPatchDto? Body { get; init; }
}
