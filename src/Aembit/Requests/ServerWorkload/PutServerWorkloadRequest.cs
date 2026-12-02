using System;
using Aembit.Models;

namespace Aembit.Requests.ServerWorkload;

/// <summary>
/// The inputs of the PutServerWorkload operation.
/// </summary>
public sealed record PutServerWorkloadRequest
{
    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// ServerWorkloadExternalDTO
    /// </summary>
    public ServerWorkloadExternalDto? Body { get; init; }
}
