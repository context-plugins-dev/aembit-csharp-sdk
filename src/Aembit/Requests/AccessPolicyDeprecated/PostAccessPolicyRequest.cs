using System;
using Aembit.Models;

namespace Aembit.Requests.AccessPolicyDeprecated;

/// <summary>
/// The inputs of the PostAccessPolicy operation.
/// </summary>
public sealed record PostAccessPolicyRequest
{
    public Guid? XAembitResourceSet { get; init; }

    /// <summary>
    /// PolicyDTO
    /// </summary>
    public PolicyDto? Body { get; init; }
}
