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
using Aembit.Requests.SsoSignOnPolicy;

namespace Aembit.Api;

public sealed class SsoSignOnPolicy
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal SsoSignOnPolicy(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Update a SSO SignOn Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SsoSignInPolicyDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutSsoSignonPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update a SSO SignOn Policy.
    /// </remarks>
    public Task<SsoSignInPolicyDto> PutSsoSignonPolicy(PutSsoSignonPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/signin-policies/sso"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SsoSignInPolicyDto>(),
            PutSsoSignonPolicyError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
