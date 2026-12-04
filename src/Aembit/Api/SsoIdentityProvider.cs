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
using Aembit.Models.AnyOf;
using Aembit.Requests.SsoIdentityProvider;

namespace Aembit.Api;

public sealed class SsoIdentityProvider
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal SsoIdentityProvider(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Delete a SSO Identity Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteIdentityProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a SSO Identity Provider identified by its ID.
    /// </remarks>
    public Task DeleteIdentityProvider(DeleteIdentityProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/sso-idps/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteIdentityProviderError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a SSO Identity Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1SsoIdpsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetIdentityProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a SSO Identity Provider identified by its ID.
    /// </remarks>
    public Task<ApiV1SsoIdpsResponse> GetIdentityProvider(GetIdentityProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/sso-idps/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1SsoIdpsResponse>(),
            GetIdentityProviderError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Verify the SSO Identity Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GenericResponseDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetIdentityProviderVerificationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Verify the SSO Identity Provider has all necessary configuration data.
    /// </remarks>
    public Task<GenericResponseDto> GetIdentityProviderVerification(GetIdentityProviderVerificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/sso-idps/{id}/verification"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GenericResponseDto>(),
            GetIdentityProviderVerificationError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a page of SSO Identity Providers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SsoIdentityProviderDtoListDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetIdentityProvidersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a page of SSO Identity Providers.
    /// </remarks>
    public Task<SsoIdentityProviderDtoListDto> GetIdentityProviders(GetIdentityProvidersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/sso-idps"),
            [],
            [
                new Param("page", request.Page),
                new Param("per-page", request.PerPage),
                new Param("filter", request.Filter),
                new Param("order", request.Order),
                new Param("group-by", request.GroupBy),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<SsoIdentityProviderDtoListDto>(),
            GetIdentityProvidersError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch a SSO Identity Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1SsoIdpsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchIdentityProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Patch a SSO Identity Provider identified by its ID.
    /// </remarks>
    public Task<ApiV1SsoIdpsResponse> PatchIdentityProvider(PatchIdentityProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/sso-idps/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV1SsoIdpsResponse>(),
            PatchIdentityProviderError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a SSO Identity Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1SsoIdpsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostIdentityProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a SSO Identity Provider.
    /// </remarks>
    public Task<ApiV1SsoIdpsResponse> PostIdentityProvider(PostIdentityProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/sso-idps"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV1SsoIdpsResponse>(),
            PostIdentityProviderError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a SSO Identity Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1SsoIdpsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutIdentityProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update a SSO Identity Provider.
    /// </remarks>
    public Task<ApiV1SsoIdpsResponse> PutIdentityProvider(PutIdentityProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/sso-idps"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV1SsoIdpsResponse>(),
            PutIdentityProviderError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
