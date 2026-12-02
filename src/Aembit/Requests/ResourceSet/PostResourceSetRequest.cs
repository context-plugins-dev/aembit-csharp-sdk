using Aembit.Models;

namespace Aembit.Requests.ResourceSet;

/// <summary>
/// The inputs of the PostResourceSet operation.
/// </summary>
public sealed record PostResourceSetRequest
{
    /// <summary>
    /// ResourceSetDTO
    /// </summary>
    public ResourceSetDto? Body { get; init; }
}
