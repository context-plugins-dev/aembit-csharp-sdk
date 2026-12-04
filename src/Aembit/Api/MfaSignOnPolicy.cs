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
using Aembit.Requests.MfaSignOnPolicy;

namespace Aembit.Api;

public sealed class MfaSignOnPolicy
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal MfaSignOnPolicy(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Update a MFA SignOn Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="MfaSignInPolicyDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutMfaSignonPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update a MFA SignOn Policy.
    /// </remarks>
    public Task<MfaSignInPolicyDto> PutMfaSignonPolicy(PutMfaSignonPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/signin-policies/mfa"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<MfaSignInPolicyDto>(),
            PutMfaSignonPolicyError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
