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
using Aembit.Requests.WorkloadEvent;

namespace Aembit.Api;

public sealed class WorkloadEvent
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal WorkloadEvent(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Get a Workload Event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EventDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWorkloadEventError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a Workload Event.
    /// </remarks>
    public Task<EventDto> GetWorkloadEvent(GetWorkloadEventRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/workload-events/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EventDto>(),
            GetWorkloadEventError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a page of Workload Events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="EventListDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetWorkloadEventsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a page of Workload Events.
    /// </remarks>
    public Task<EventListDto> GetWorkloadEvents(GetWorkloadEventsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/workload-events"),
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
                new Param("application-protocol", request.ApplicationProtocol),
                new Param("severity", request.Severity),
                new Param("source-workload", request.SourceWorkload),
                new Param("target-workload", request.TargetWorkload),
                new Param("user-id", request.UserId),
            ],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<EventListDto>(),
            GetWorkloadEventsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
