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
using Aembit.Requests.CredentialProviderV2;

namespace Aembit.Api;

public sealed class CredentialProviderV2
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal CredentialProviderV2(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Delete a Credential Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCredentialProvider2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a Credential Provider identified by its ID.
    /// </remarks>
    public Task DeleteCredentialProvider2(DeleteCredentialProvider2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/credential-providers/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteCredentialProvider2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a Credential Provider Authorization URL
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCredentialProviderAuthorizationV2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a Credential Provider Authorization URL identified by the Credential Provider ID.
    /// </remarks>
    public Task GetCredentialProviderAuthorizationV2(GetCredentialProviderAuthorizationV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/credential-providers/{id}/authorize"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            VoidResponse.Instance,
            GetCredentialProviderAuthorizationV2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Verify the Credential Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GenericResponseDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCredentialProviderVerificationV2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Verify the Credential Provider will successfully return a credential.
    /// </remarks>
    public Task<GenericResponseDto> GetCredentialProviderVerificationV2(GetCredentialProviderVerificationV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/credential-providers/{id}/verification"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GenericResponseDto>(),
            GetCredentialProviderVerificationV2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a Credential Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2CredentialProvidersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCredentialProvider2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a Credential Provider identified by its ID.
    /// </remarks>
    public Task<ApiV2CredentialProvidersResponse> GetCredentialProvider2(GetCredentialProvider2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/credential-providers/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV2CredentialProvidersResponse>(),
            GetCredentialProvider2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a page of Credential Providers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CredentialProviderV2DtoCredentialProviderListDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCredentialProvidersV2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a page of Credential Providers.
    /// </remarks>
    public Task<CredentialProviderV2DtoCredentialProviderListDto> GetCredentialProvidersV2(GetCredentialProvidersV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/credential-providers"),
            [],
            [
                new Param("page", request.Page),
                new Param("per-page", request.PerPage),
                new Param("filter", request.Filter),
                new Param("order", request.Order),
                new Param("group-by", request.GroupBy),
            ],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CredentialProviderV2DtoCredentialProviderListDto>(),
            GetCredentialProvidersV2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch a Credential Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2CredentialProvidersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchCredentialProviderV2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Patch a Credential Provider.
    /// </remarks>
    public Task<ApiV2CredentialProvidersResponse> PatchCredentialProviderV2(PatchCredentialProviderV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/credential-providers/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV2CredentialProvidersResponse>(),
            PatchCredentialProviderV2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a Credential Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2CredentialProvidersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostCredentialProvider2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a Credential Provider.
    /// </remarks>
    public Task<ApiV2CredentialProvidersResponse> PostCredentialProvider2(PostCredentialProvider2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/credential-providers"),
            [],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV2CredentialProvidersResponse>(),
            PostCredentialProvider2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a Credential Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2CredentialProvidersResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutCredentialProvider2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update a Credential Provider.
    /// </remarks>
    public Task<ApiV2CredentialProvidersResponse> PutCredentialProvider2(PutCredentialProvider2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/credential-providers"),
            [],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV2CredentialProvidersResponse>(),
            PutCredentialProvider2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
