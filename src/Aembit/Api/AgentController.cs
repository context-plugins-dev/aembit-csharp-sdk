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
using Aembit.Requests.AgentController;

namespace Aembit.Api;

public sealed class AgentController
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal AgentController(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Delete an Agent Controller
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAgentControllerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete an Agent Controller identified by its ID.
    /// </remarks>
    public Task DeleteAgentController(DeleteAgentControllerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/agent-controllers/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteAgentControllerError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get an Agent Controller
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AgentControllerDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAgentControllerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get an Agent Controller identified by its ID.
    /// </remarks>
    public Task<AgentControllerDto> GetAgentController(GetAgentControllerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/agent-controllers/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AgentControllerDto>(),
            GetAgentControllerError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a page of Agent Controllers
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AgentControllerListDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAgentControllersError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a page of Agent Controllers.
    /// </remarks>
    public Task<AgentControllerListDto> GetAgentControllers(GetAgentControllersRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/agent-controllers"),
            [],
            [
                new Param("page", request.Page),
                new Param("per-page", request.PerPage),
                new Param("filter", request.Filter),
                new Param("order", request.Order),
                new Param("group-by", request.GroupBy),
                new Param("check-tls-type", request.CheckTlsType),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AgentControllerListDto>(),
            GetAgentControllersError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch an Agent Controller
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AgentControllerDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchAgentControllerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Patch an Agent Controller identified by its ID.
    /// </remarks>
    public Task<AgentControllerDto> PatchAgentController(PatchAgentControllerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/agent-controllers/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AgentControllerDto>(),
            PatchAgentControllerError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create an Agent Controller
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AgentControllerDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostAgentControllerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create an Agent Controller.
    /// </remarks>
    public Task<AgentControllerDto> PostAgentController(PostAgentControllerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/agent-controllers"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AgentControllerDto>(),
            PostAgentControllerError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Generate a Device Code for an Agent Controller
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AgentControllerDeviceCodeDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostAgentControllerDeviceCodeError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Generate a Device Code for an Agent Controller.
    /// </remarks>
    public Task<AgentControllerDeviceCodeDto> PostAgentControllerDeviceCode(PostAgentControllerDeviceCodeRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/agent-controllers/{agentControllerExternalId}/device-code"),
            [new TemplateParam("agentControllerExternalId", request.AgentControllerExternalId)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            EmptyBody.Instance,
            JsonResponse.Create<AgentControllerDeviceCodeDto>(),
            PostAgentControllerDeviceCodeError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an Agent Controller
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AgentControllerDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutAgentControllerError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an Agent Controller.
    /// </remarks>
    public Task<AgentControllerDto> PutAgentController(PutAgentControllerRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/agent-controllers"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AgentControllerDto>(),
            PutAgentControllerError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
