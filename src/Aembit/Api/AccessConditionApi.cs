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
using Aembit.Requests.AccessConditionApi;

namespace Aembit.Api;

public sealed class AccessConditionApi
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal AccessConditionApi(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Delete a single Access Condition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAccessConditionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a specific Access Condition identified by its ID.
    /// </remarks>
    public Task DeleteAccessCondition(DeleteAccessConditionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/access-conditions/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteAccessConditionError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the identified Access Condition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AccessConditionDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAccessConditionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the Access Condition identified by its ID.
    /// </remarks>
    public Task<AccessConditionDto> GetAccessCondition(GetAccessConditionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/access-conditions/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AccessConditionDto>(),
            GetAccessConditionError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a page of Access Conditions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AccessConditionDtoAccessConditionListDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAccessConditionsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a page of Aembit Access Conditions.
    /// </remarks>
    public Task<AccessConditionDtoAccessConditionListDto> GetAccessConditions(GetAccessConditionsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/access-conditions"),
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
            JsonResponse.Create<AccessConditionDtoAccessConditionListDto>(),
            GetAccessConditionsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch a single Access Condition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AccessConditionDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchAccessConditionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Patch a specific Access Condition identified by its ID.
    /// </remarks>
    public Task<AccessConditionDto> PatchAccessCondition(PatchAccessConditionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/access-conditions/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AccessConditionDto>(),
            PatchAccessConditionError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create an Access Condition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AccessConditionDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostAccessConditionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create an Aembit Access Condition which can then be associated with an Access Policy.
    /// </remarks>
    public Task<AccessConditionDto> PostAccessCondition(PostAccessConditionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/access-conditions"),
            [],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AccessConditionDto>(),
            PostAccessConditionError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a single Access Condition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AccessConditionDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutAccessConditionError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update a specific Access Condition identified by its ID.
    /// </remarks>
    public Task<AccessConditionDto> PutAccessCondition(PutAccessConditionRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/access-conditions"),
            [],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<AccessConditionDto>(),
            PutAccessConditionError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
