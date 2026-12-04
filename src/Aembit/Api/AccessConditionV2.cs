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
using Aembit.Requests.AccessConditionV2;

namespace Aembit.Api;

public sealed class AccessConditionV2
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal AccessConditionV2(RawClient rawClient, Server server)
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
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAccessCondition2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete a specific Access Condition identified by its ID.
    /// </remarks>
    public Task DeleteAccessCondition2(DeleteAccessCondition2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/access-conditions/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteAccessCondition2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the identified Access Condition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2AccessConditionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAccessCondition2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the Access Condition identified by its ID.
    /// </remarks>
    public Task<ApiV2AccessConditionsResponse> GetAccessCondition2(GetAccessCondition2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/access-conditions/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<ApiV2AccessConditionsResponse>(),
            GetAccessCondition2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a page of Access Conditions
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AccessConditionV2DtoAccessConditionListDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAccessConditions2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a page of Aembit Access Conditions.
    /// </remarks>
    public Task<AccessConditionV2DtoAccessConditionListDto> GetAccessConditions2(GetAccessConditions2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/access-conditions"),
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
            JsonResponse.Create<AccessConditionV2DtoAccessConditionListDto>(),
            GetAccessConditions2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch a single Access Condition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2AccessConditionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchAccessCondition2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Patch a specific Access Condition identified by its ID.
    /// </remarks>
    public Task<ApiV2AccessConditionsResponse> PatchAccessCondition2(PatchAccessCondition2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/access-conditions/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV2AccessConditionsResponse>(),
            PatchAccessCondition2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create an Access Condition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2AccessConditionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostAccessCondition2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create an Aembit Access Condition which can then be associated with an Access Policy.
    /// </remarks>
    public Task<ApiV2AccessConditionsResponse> PostAccessCondition2(PostAccessCondition2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/access-conditions"),
            [],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV2AccessConditionsResponse>(),
            PostAccessCondition2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update a single Access Condition
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiV2AccessConditionsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutAccessCondition2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update a specific Access Condition identified by its ID.
    /// </remarks>
    public Task<ApiV2AccessConditionsResponse> PutAccessCondition2(PutAccessCondition2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/access-conditions"),
            [],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<ApiV2AccessConditionsResponse>(),
            PutAccessCondition2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
