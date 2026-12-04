using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Aembit.Core;
using Aembit.Core.Exceptions;
using Aembit.Core.Models;
using Aembit.Core.Request;
using Aembit.Core.Response;
using Aembit.Errors;
using Aembit.Models;
using Aembit.Requests.Credentials;

namespace Aembit.Api;

public sealed class Credentials
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal Credentials(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get credentials for a Client Workload
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CredentialsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="EdgeApiGetCredentialsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves credentials for a Client Workload based on configured Access Policies
    /// </remarks>
    public Task<CredentialsResponse> EdgeApiGetCredentials(EdgeApiGetCredentialsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/edge/v1/credentials"),
            [],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CredentialsResponse>(),
            EdgeApiGetCredentialsError.Response,
            _auth.EdgeApiAuth,
            requestOptions,
            cancellationToken);
}
