using System;
using System.Collections.Generic;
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
using Aembit.Requests.CredentialProviderIntegration;

namespace Aembit.Api;

public sealed class CredentialProviderIntegration
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal CredentialProviderIntegration(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Delete a Credential Provider Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteCredentialProviderIntegrationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a Credential Provider Integration identified by its ID.
    /// </remarks>
    public Task DeleteCredentialProviderIntegration(DeleteCredentialProviderIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/credential-integrations/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteCredentialProviderIntegrationError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a Credential Provider Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1CredentialIntegrationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCredentialProviderIntegrationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a Credential Provider Integration identified by its ID.
    /// </remarks>
    public Task<ApiV1CredentialIntegrationsResponse> GetCredentialProviderIntegration(GetCredentialProviderIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/credential-integrations/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1CredentialIntegrationsResponse>(),
            GetCredentialProviderIntegrationError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a list of Credential Provider Integrations by type
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="GuidStringKeyValuePairDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCredentialProviderIntegrationListError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a list of Credential Provider Integrations by type. The most common usage is to populate a dropdown or selection list in the UI.
    /// </remarks>
    public Task<IReadOnlyList<GuidStringKeyValuePairDto>> GetCredentialProviderIntegrationList(GetCredentialProviderIntegrationListRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/credential-integrations/list/{type}"),
            [new TemplateParam("type", request.Type)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<GuidStringKeyValuePairDto>>(),
            GetCredentialProviderIntegrationListError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a page of Credential Provider Integrations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ListCredentialProviderIntegrationDtoListDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetCredentialProviderIntegrationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a page of Credential Provider Integrations.
    /// </remarks>
    public Task<ListCredentialProviderIntegrationDtoListDto> GetCredentialProviderIntegrations(GetCredentialProviderIntegrationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/credential-integrations"),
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
            JsonResponse.Create<ListCredentialProviderIntegrationDtoListDto>(),
            GetCredentialProviderIntegrationsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch a Credential Provider Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1CredentialIntegrationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchCredentialProviderIntegrationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Patch a Credential Provider Integration identified by its ID.
    /// </remarks>
    public Task<ApiV1CredentialIntegrationsResponse> PatchCredentialProviderIntegration(PatchCredentialProviderIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/credential-integrations/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV1CredentialIntegrationsResponse>(),
            PatchCredentialProviderIntegrationError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a Credential Provider Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1CredentialIntegrationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostCredentialProviderIntegrationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a Credential Provider Integration.
    /// </remarks>
    public Task<ApiV1CredentialIntegrationsResponse> PostCredentialProviderIntegration(PostCredentialProviderIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/credential-integrations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV1CredentialIntegrationsResponse>(),
            PostCredentialProviderIntegrationError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a Credential Provider Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1CredentialIntegrationsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutCredentialProviderIntegrationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update a Credential Provider Integration.
    /// </remarks>
    public Task<ApiV1CredentialIntegrationsResponse> PutCredentialProviderIntegration(PutCredentialProviderIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/credential-integrations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV1CredentialIntegrationsResponse>(),
            PutCredentialProviderIntegrationError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
