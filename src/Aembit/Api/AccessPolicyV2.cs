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
using Aembit.Requests.AccessPolicyV2;

namespace Aembit.Api;

public sealed class AccessPolicyV2
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal AccessPolicyV2(RawClient rawClient, Server server)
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
    /// <exception cref="ApiException{TError}"> of <see cref="DeleteAccessPolicyV2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Delete an Access Policy.
    /// </remarks>
    public Task DeleteAccessPolicyV2(DeleteAccessPolicyV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/access-policies/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Delete,
            EmptyBody.Instance,
            VoidResponse.Instance,
            DeleteAccessPolicyV2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a page of Access Policies
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPolicyDtoListDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAccessPoliciesV2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieve a page of Access Policies.
    /// </remarks>
    public Task<GetPolicyDtoListDto> GetAccessPoliciesV2(GetAccessPoliciesV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/access-policies"),
            [],
            [
                new Param("page", request.Page),
                new Param("per-page", request.PerPage),
                new Param("filter", request.Filter),
                new Param("order", request.Order),
                new Param("group-by", request.GroupBy),
                new Param("query", request.Query),
            ],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPolicyDtoListDto>(),
            GetAccessPoliciesV2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the identified Access Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPolicyDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAccessPolicyByWorkloadsV2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the Access Policy identified by a Client and Server Workload.
    /// </remarks>
    public Task<GetPolicyDto> GetAccessPolicyByWorkloadsV2(GetAccessPolicyByWorkloadsV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/access-policies/getByWorkloadIds/{clientWorkloadId}/{serverWorkloadId}"),
            [
                new TemplateParam("clientWorkloadId", request.ClientWorkloadId),
                new TemplateParam("serverWorkloadId", request.ServerWorkloadId),
            ],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPolicyDto>(),
            GetAccessPolicyByWorkloadsV2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets a credential mappings of Access Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PolicyNoteDtoListDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAccessPolicyCredentialMappingsV2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves credential mappings of Access Policy.
    /// </remarks>
    public Task<PolicyNoteDtoListDto> GetAccessPolicyCredentialMappingsV2(GetAccessPolicyCredentialMappingsV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/access-policies/{id}/credential-mappings"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PolicyNoteDtoListDto>(),
            GetAccessPolicyCredentialMappingsV2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Gets notes for an Access Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="PolicyNoteDtoListDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAccessPolicyNotesV2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Retrieves note information for an Access Policy.
    /// </remarks>
    public Task<PolicyNoteDtoListDto> GetAccessPolicyNotesV2(GetAccessPolicyNotesV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/access-policies/{id}/notes"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<PolicyNoteDtoListDto>(),
            GetAccessPolicyNotesV2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get the identified Access Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetPolicyDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAccessPolicyV2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get the Access Policy identified by its ID.
    /// </remarks>
    public Task<GetPolicyDto> GetAccessPolicyV2(GetAccessPolicyV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/access-policies/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetPolicyDto>(),
            GetAccessPolicyV2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Patch an Access Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreatePolicyDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PatchAccessPolicyV2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Patch an Access Policy.
    /// </remarks>
    public Task<CreatePolicyDto> PatchAccessPolicyV2(PatchAccessPolicyV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/access-policies/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            new HttpMethod("PATCH"),
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePolicyDto>(),
            PatchAccessPolicyV2Error.Response,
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
    /// <exception cref="ApiException{TError}"> of <see cref="PostAccessPolicyNoteV2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Add a note to an Access Policy.
    /// </remarks>
    public Task PostAccessPolicyNoteV2(PostAccessPolicyNoteV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/access-policies/{id}/notes"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            VoidResponse.Instance,
            PostAccessPolicyNoteV2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Create an Access Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreatePolicyDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PostAccessPolicyV2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Create an Access Policy.
    /// </remarks>
    public Task<CreatePolicyDto> PostAccessPolicyV2(PostAccessPolicyV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/access-policies"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Post,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePolicyDto>(),
            PostAccessPolicyV2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Update an Access Policy
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="CreatePolicyDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="PutAccessPolicyV2Error"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Update an Access Policy.
    /// </remarks>
    public Task<CreatePolicyDto> PutAccessPolicyV2(PutAccessPolicyV2Request request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v2/access-policies"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<CreatePolicyDto>(),
            PutAccessPolicyV2Error.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
