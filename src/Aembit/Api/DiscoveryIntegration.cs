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
using Aembit.Requests.DiscoveryIntegration;

namespace Aembit.Api;

public sealed class DiscoveryIntegration
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal DiscoveryIntegration(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Delete an Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteDiscoveryIntegrationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete an Integration as identified by its ID.
    /// </remarks>
    public Task DeleteDiscoveryIntegration(DeleteDiscoveryIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/discovery-integrations/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteDiscoveryIntegrationError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get an Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DiscoveryIntegrationDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDiscoveryIntegrationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get an Integration.
    /// </remarks>
    public Task<DiscoveryIntegrationDto> GetDiscoveryIntegration(GetDiscoveryIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/discovery-integrations/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DiscoveryIntegrationDto>(),
            GetDiscoveryIntegrationError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a page of Integrations
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DiscoveryIntegrationListDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetDiscoveryIntegrationsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a page of Integrations.
    /// </remarks>
    public Task<DiscoveryIntegrationListDto> GetDiscoveryIntegrations(GetDiscoveryIntegrationsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/discovery-integrations"),
            [],
            [
                new Param("page", request.Page),
                new Param("per-page", request.PerPage),
                new Param("filter", request.Filter),
                new Param("order", request.Order),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<DiscoveryIntegrationListDto>(),
            GetDiscoveryIntegrationsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch an Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DiscoveryIntegrationDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchDiscoveryIntegrationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Patch an Integration as identified by its ID.
    /// </remarks>
    public Task<DiscoveryIntegrationDto> PatchDiscoveryIntegration(PatchDiscoveryIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/discovery-integrations/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DiscoveryIntegrationDto>(),
            PatchDiscoveryIntegrationError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create an Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DiscoveryIntegrationDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostDiscoveryIntegrationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create an Integration.
    /// </remarks>
    public Task<DiscoveryIntegrationDto> PostDiscoveryIntegration(PostDiscoveryIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/discovery-integrations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DiscoveryIntegrationDto>(),
            PostDiscoveryIntegrationError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an Integration
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="DiscoveryIntegrationDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutDiscoveryIntegrationError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an Integration.
    /// </remarks>
    public Task<DiscoveryIntegrationDto> PutDiscoveryIntegration(PutDiscoveryIntegrationRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/discovery-integrations"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<DiscoveryIntegrationDto>(),
            PutDiscoveryIntegrationError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
