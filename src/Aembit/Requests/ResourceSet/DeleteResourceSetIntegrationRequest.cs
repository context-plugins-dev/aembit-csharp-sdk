using System;

namespace Aembit.Requests.ResourceSet;

/// <summary>
/// The inputs of the DeleteResourceSetIntegration operation.
/// </summary>
public sealed record DeleteResourceSetIntegrationRequest
{
    /// <summary>
    /// ID of Resource Set
    /// </summary>
    public required Guid Id { get; init; }
}
