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
using Aembit.Requests.TrustProviderSecret;

namespace Aembit.Api;

public sealed class TrustProviderSecret
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal TrustProviderSecret(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Delete a Trust Provider Secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteTrustProviderSecretError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a Trust Provider Secret identified by its ID.
    /// </remarks>
    public Task DeleteTrustProviderSecret(DeleteTrustProviderSecretRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/trust-providers/{tpId}/secrets/{secretId}"),
            [new TemplateParam("tpId", request.TpId), new TemplateParam("secretId", request.SecretId)],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteTrustProviderSecretError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a Trust Provider Secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TrustProviderDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTrustProviderSecretError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a Trust Provider Secret identified by its ID.
    /// </remarks>
    public Task<TrustProviderDto> GetTrustProviderSecret(GetTrustProviderSecretRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/trust-providers/{tpId}/secrets/{secretId}"),
            [new TemplateParam("tpId", request.TpId), new TemplateParam("secretId", request.SecretId)],
            [],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TrustProviderDto>(),
            GetTrustProviderSecretError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a page of Trust Provider Secrets
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TrustProviderSecretDtoListDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetTrustProvidersSecretsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a page of Trust Provider Secrets.
    /// </remarks>
    public Task<TrustProviderSecretDtoListDto> GetTrustProvidersSecrets(GetTrustProvidersSecretsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/trust-providers/{tpId}/secrets"),
            [new TemplateParam("tpId", request.TpId)],
            [
                new Param("page", request.Page),
                new Param("per-page", request.PerPage),
                new Param("filter", request.Filter),
                new Param("order", request.Order),
            ],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<TrustProviderSecretDtoListDto>(),
            GetTrustProvidersSecretsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a Trust Provider Secret
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="TrustProviderSecretDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostTrustProviderSecretError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a Trust Provider Secret.
    /// </remarks>
    public Task<TrustProviderSecretDto> PostTrustProviderSecret(PostTrustProviderSecretRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/trust-providers/{tpId}/secrets"),
            [new TemplateParam("tpId", request.TpId)],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<TrustProviderSecretDto>(),
            PostTrustProviderSecretError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
