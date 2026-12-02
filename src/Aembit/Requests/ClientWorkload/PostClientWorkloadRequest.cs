using System;
using Aembit.Models;

namespace Aembit.Requests.ClientWorkload;

/// <summary>
/// The inputs of the PostClientWorkload operation.
/// </summary>
public sealed record PostClientWorkloadRequest
{
    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// ClientWorkloadExternalDTO
    /// </summary>
    public ClientWorkloadExternalDto? Body { get; init; }
}
