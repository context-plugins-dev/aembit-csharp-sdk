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
using Aembit.Requests.ServerWorkload;

namespace Aembit.Api;

public sealed class ServerWorkload
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal ServerWorkload(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Delete a Server Workload
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteServerWorkloadError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a Server Workload identified by its ID.
    /// </remarks>
    public Task DeleteServerWorkload(DeleteServerWorkloadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/server-workloads/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteServerWorkloadError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a Server Workload
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ServerWorkloadExternalDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetServerWorkloadError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a Server Workload identified by its ID.
    /// </remarks>
    public Task<ServerWorkloadExternalDto> GetServerWorkload(GetServerWorkloadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/server-workloads/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ServerWorkloadExternalDto>(),
            GetServerWorkloadError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a page of Server Workloads
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ServerWorkloadListDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetServerWorkloadsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a page of Server Workloads.
    /// </remarks>
    public Task<ServerWorkloadListDto> GetServerWorkloads(GetServerWorkloadsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/server-workloads"),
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
            JsonResponse.Create<ServerWorkloadListDto>(),
            GetServerWorkloadsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch a Server Workload
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ServerWorkloadExternalDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchServerWorkloadError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Patch a Server Workload.
    /// </remarks>
    public Task<ServerWorkloadExternalDto> PatchServerWorkload(PatchServerWorkloadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/server-workloads/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ServerWorkloadExternalDto>(),
            PatchServerWorkloadError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create a Server Workload
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ServerWorkloadExternalDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostServerWorkloadError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create a Server Workload.
    /// </remarks>
    public Task<ServerWorkloadExternalDto> PostServerWorkload(PostServerWorkloadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/server-workloads"),
            [],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ServerWorkloadExternalDto>(),
            PostServerWorkloadError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a Server Workload
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ServerWorkloadExternalDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutServerWorkloadError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update a Server Workload.
    /// </remarks>
    public Task<ServerWorkloadExternalDto> PutServerWorkload(PutServerWorkloadRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/server-workloads"),
            [],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ServerWorkloadExternalDto>(),
            PutServerWorkloadError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
