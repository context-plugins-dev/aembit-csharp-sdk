using System;
using Aembit.Models;

namespace Aembit.Requests.Credentials;

/// <summary>
/// The inputs of the EdgeApiGetCredentials operation.
/// </summary>
public sealed record EdgeApiGetCredentialsRequest
{
    /// <summary>
    /// The Resource Set ID of the Access Policy to be used for this credential request. If not specified, the default Resource Set will be used.
    /// </summary>
    public Guid? XAembitResourceSet { get; init; }

    public CredentialsRequest? Body { get; init; }
}
