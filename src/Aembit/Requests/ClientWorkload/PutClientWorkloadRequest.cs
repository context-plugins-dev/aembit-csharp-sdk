using System;
using Aembit.Models;

namespace Aembit.Requests.ClientWorkload;

/// <summary>
/// The inputs of the PutClientWorkload operation.
/// </summary>
public sealed record PutClientWorkloadRequest
{
    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// ClientWorkloadExternalDTO
    /// </summary>
    public ClientWorkloadExternalDto? Body { get; init; }
}
