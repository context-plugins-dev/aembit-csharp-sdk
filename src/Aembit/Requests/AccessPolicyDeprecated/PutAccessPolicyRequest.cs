using System;
using Aembit.Models;

namespace Aembit.Requests.AccessPolicyDeprecated;

/// <summary>
/// The inputs of the PutAccessPolicy operation.
/// </summary>
public sealed record PutAccessPolicyRequest
{
    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// PolicyDTO
    /// </summary>
    public PolicyDto? Body { get; init; }
}
