using System;
using Aembit.Models;

namespace Aembit.Requests.ServerWorkload;

/// <summary>
/// The inputs of the PostServerWorkload operation.
/// </summary>
public sealed record PostServerWorkloadRequest
{
    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// ServerWorkloadExternalDTO
    /// </summary>
    public ServerWorkloadExternalDto? Body { get; init; }
}
