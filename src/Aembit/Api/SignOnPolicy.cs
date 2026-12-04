using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Aembit.Core;
using Aembit.Core.Authentication;
using Aembit.Core.Exceptions;
using Aembit.Core.Request;
using Aembit.Core.Response;
using Aembit.Errors;
using Aembit.Models;

namespace Aembit.Api;

public sealed class SignOnPolicy
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal SignOnPolicy(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Get a SignOn Policy
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetSignInPolicyDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetSignonPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a SignOn Policy by its name.
    /// </remarks>
    public Task<GetSignInPolicyDto> GetSignonPolicy(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/signin-policies"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetSignInPolicyDto>(),
            GetSignonPolicyError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
