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
using Aembit.Requests.CredentialProviderDeprecated;

namespace Aembit.Api;

public sealed class CredentialProviderDeprecated
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal CredentialProviderDeprecated(RawClient rawClient, Server server)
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
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCredentialProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a Credential Provider identified by its ID.
    /// </remarks>
    public Task DeleteCredentialProvider(DeleteCredentialProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/credential-providers/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteCredentialProviderError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a Credential Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CredentialProviderUidto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCredentialProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a Credential Provider identified by its ID.
    /// </remarks>
    public Task<CredentialProviderUidto> GetCredentialProvider(GetCredentialProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/credential-providers/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<CredentialProviderUidto>(),
            GetCredentialProviderError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="GetCredentialProviderAuthorizationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a Credential Provider Authorization URL identified by the Credential Provider ID.
    /// </remarks>
    public Task GetCredentialProviderAuthorization(GetCredentialProviderAuthorizationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/credential-providers/{id}/authorize"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            VoidResponse.Instance,
            GetCredentialProviderAuthorizationError.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="GetCredentialProviderVerificationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Verify the Credential Provider will successfully return a credential.
    /// </remarks>
    public Task<GenericResponseDto> GetCredentialProviderVerification(GetCredentialProviderVerificationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/credential-providers/{id}/verification"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GenericResponseDto>(),
            GetCredentialProviderVerificationError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a page of Credential Providers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CredentialProviderUidtoCredentialProviderListDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCredentialProvidersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a page of Credential Providers.
    /// </remarks>
    public Task<CredentialProviderUidtoCredentialProviderListDto> GetCredentialProviders(GetCredentialProvidersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/credential-providers"),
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
            JsonResponse.Create<CredentialProviderUidtoCredentialProviderListDto>(),
            GetCredentialProvidersError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch a Credential Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CredentialProviderUidto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchCredentialProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Patch a Credential Provider.
    /// </remarks>
    public Task<CredentialProviderUidto> PatchCredentialProvider(PatchCredentialProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/credential-providers/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CredentialProviderUidto>(),
            PatchCredentialProviderError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a Credential Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CredentialProviderUidto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostCredentialProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a Credential Provider.
    /// </remarks>
    public Task<CredentialProviderUidto> PostCredentialProvider(PostCredentialProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/credential-providers"),
            [],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CredentialProviderUidto>(),
            PostCredentialProviderError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a Credential Provider
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CredentialProviderUidto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutCredentialProviderError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update a Credential Provider.
    /// </remarks>
    public Task<CredentialProviderUidto> PutCredentialProvider(PutCredentialProviderRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/credential-providers"),
            [],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CredentialProviderUidto>(),
            PutCredentialProviderError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
