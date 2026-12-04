using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Aembit.Core;
using Aembit.Core.Authentication;
using Aembit.Core.Exceptions;
using Aembit.Core.Models;
using Aembit.Core.Request;
using Aembit.Core.Response;
using Aembit.Errors;
using Aembit.Models;
using Aembit.Requests.Auth;

namespace Aembit.Api;

public sealed class Auth
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Auth(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Authenticate to the Edge API
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TokenDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="EdgeApiAuthError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Bootstraps a session with the Aembit Edge API. This endpoint authenticates a Client Workload by
    /// verifying its identity against a specific Aembit Trust Provider. The Trust Provider must be configured in the
    /// Aembit Console to match the environment where the workload is running. Supported Trust Provider types include
    /// AWS Metadata Service, AWS Role, GCP Identity Token, GitHub Action ID Token, GitLab Job ID Token, Kubernetes Service Account,
    /// OIDC ID Token, and Terraform Cloud Identity Token.
    /// </remarks>
    public Task<TokenDto> EdgeApiAuth(EdgeApiAuthRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/edge/v1/auth"),
            [],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TokenDto>(),
            EdgeApiAuthError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
