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
using Aembit.Requests.AccessPolicyDeprecated;

namespace Aembit.Api;

public sealed class AccessPolicyDeprecated
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal AccessPolicyDeprecated(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Delete an Access Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAccessPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete an Access Policy.
    /// </remarks>
    public Task DeleteAccessPolicy(DeleteAccessPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/access-policies/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteAccessPolicyError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a page of Access Policies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PolicyListDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAccessPoliciesError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a page of Access Policies.
    /// </remarks>
    public Task<PolicyListDto> GetAccessPolicies(GetAccessPoliciesRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/access-policies"),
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
            JsonResponse.Create<PolicyListDto>(),
            GetAccessPoliciesError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the identified Access Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PolicyExternalDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAccessPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the Access Policy identified by its ID.
    /// </remarks>
    public Task<PolicyExternalDto> GetAccessPolicy(GetAccessPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/access-policies/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PolicyExternalDto>(),
            GetAccessPolicyError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the identified Access Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PolicyExternalDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAccessPolicyByWorkloadsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the Access Policy identified by a Client and Server Workload.
    /// </remarks>
    public Task<PolicyExternalDto> GetAccessPolicyByWorkloads(GetAccessPolicyByWorkloadsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/access-policies/getByWorkloadIds/{clientWorkloadId}/{serverWorkloadId}"),
            [
                new TemplateParam("clientWorkloadId", request.ClientWorkloadId),
                new TemplateParam("serverWorkloadId", request.ServerWorkloadId),
            ],
            [],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PolicyExternalDto>(),
            GetAccessPolicyByWorkloadsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch an Access Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PolicyDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchAccessPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Patch an Access Policy.
    /// </remarks>
    public Task<PolicyDto> PatchAccessPolicy(PatchAccessPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/access-policies/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PolicyDto>(),
            PatchAccessPolicyError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create an Access Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PolicyDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostAccessPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create an Access Policy.
    /// </remarks>
    public Task<PolicyDto> PostAccessPolicy(PostAccessPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/access-policies"),
            [],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PolicyDto>(),
            PostAccessPolicyError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Add a note to an Access Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostAccessPolicyNoteError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Add a note to an Access Policy.
    /// </remarks>
    public Task PostAccessPolicyNote(PostAccessPolicyNoteRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/access-policies/{id}/notes"),
            [new TemplateParam("id", request.Id)],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            VoidResponse.Instance,
            PostAccessPolicyNoteError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an Access Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PolicyDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutAccessPolicyError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an Access Policy.
    /// </remarks>
    public Task<PolicyDto> PutAccessPolicy(PutAccessPolicyRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/access-policies"),
            [],
            [],
            [
                new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet),
                new HeaderParam("Idempotency-Key", Guid.NewGuid()),
            ],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<PolicyDto>(),
            PutAccessPolicyError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
