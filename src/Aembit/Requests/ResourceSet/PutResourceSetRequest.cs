using Aembit.Models;

namespace Aembit.Requests.ResourceSet;

/// <summary>
/// The inputs of the PutResourceSet operation.
/// </summary>
public sealed record PutResourceSetRequest
{
    /// <summary>
    /// ResourceSetDTO
    /// </summary>
    public ResourceSetDto? Body { get; init; }
}
