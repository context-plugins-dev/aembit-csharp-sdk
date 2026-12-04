using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Aembit.Core;
using Aembit.Core.Authentication;
using Aembit.Core.Exceptions;
using Aembit.Core.Extensions;
using Aembit.Core.Models;
using Aembit.Core.Request;
using Aembit.Core.Response;
using Aembit.Errors;
using Aembit.Models;
using Aembit.Requests.AccessAuthorizationEvent;

namespace Aembit.Api;

public sealed class AccessAuthorizationEvent
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal AccessAuthorizationEvent(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Get an Access Authorization Event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AuthorizationEventDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAccessAuthorizationEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get an Access Authorization Event identified by its ID.
    /// </remarks>
    public Task<AuthorizationEventDto> GetAccessAuthorizationEvent(GetAccessAuthorizationEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/authorization-events/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AuthorizationEventDto>(),
            GetAccessAuthorizationEventError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a page of Access Authorization Events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AuthorizationEventListDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAccessAuthorizationEventsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a page of Access Authorization Events.
    /// </remarks>
    public Task<AuthorizationEventListDto> GetAccessAuthorizationEvents(GetAccessAuthorizationEventsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/authorization-events"),
            [],
            [
                new Param("page", request.Page),
                new Param("per-page", request.PerPage),
                new Param("order", request.Order),
                new Param("search", request.Search),
                new Param("span-last-minutes", request.SpanLastMinutes),
                new Param("span-last-hours", request.SpanLastHours),
                new Param("start-date", request.StartDate?.ToIso8601()),
                new Param("end-date", request.EndDate?.ToIso8601()),
                new Param("severity", request.Severity),
                new Param("event-type", request.EventType),
            ],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AuthorizationEventListDto>(),
            GetAccessAuthorizationEventsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
