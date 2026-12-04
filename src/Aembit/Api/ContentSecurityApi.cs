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
using Aembit.Requests.ContentSecurityApi;

namespace Aembit.Api;

public sealed class ContentSecurityApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal ContentSecurityApi(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Delete a Content Security
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteContentSecurityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a Content Security identified by its ID.
    /// </remarks>
    public Task DeleteContentSecurity(DeleteContentSecurityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/content-security/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteContentSecurityError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a Content Security
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1ContentSecurityResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetContentSecurityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a Content Security identified by its ID.
    /// </remarks>
    public Task<ApiV1ContentSecurityResponse> GetContentSecurity(GetContentSecurityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/content-security/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV1ContentSecurityResponse>(),
            GetContentSecurityError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a page of Content Security
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ContentSecurityDtoListDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetContentSecurityListError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a page of Content Security.
    /// </remarks>
    public Task<ContentSecurityDtoListDto> GetContentSecurityList(GetContentSecurityListRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/content-security"),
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
            JsonResponse.Create<ContentSecurityDtoListDto>(),
            GetContentSecurityListError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch a Content Security
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1ContentSecurityResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchContentSecurityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Patch a Content Security identified by its ID.
    /// </remarks>
    public Task<ApiV1ContentSecurityResponse> PatchContentSecurity(PatchContentSecurityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/content-security/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV1ContentSecurityResponse>(),
            PatchContentSecurityError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a Content Security
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1ContentSecurityResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostContentSecurityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a Content Security.
    /// </remarks>
    public Task<ApiV1ContentSecurityResponse> PostContentSecurity(PostContentSecurityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/content-security"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV1ContentSecurityResponse>(),
            PostContentSecurityError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a Content Security
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV1ContentSecurityResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutContentSecurityError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update a Content Security.
    /// </remarks>
    public Task<ApiV1ContentSecurityResponse> PutContentSecurity(PutContentSecurityRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/content-security"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV1ContentSecurityResponse>(),
            PutContentSecurityError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
