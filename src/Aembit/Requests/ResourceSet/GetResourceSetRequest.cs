using System;

namespace Aembit.Requests.ResourceSet;

/// <summary>
/// The inputs of the GetResourceSet operation.
/// </summary>
public sealed record GetResourceSetRequest
{
    /// <summary>
    /// ID of Resource Set
    /// </summary>
    public required Guid Id { get; init; }
}
