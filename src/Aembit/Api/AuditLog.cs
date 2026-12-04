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
using Aembit.Requests.AuditLog;

namespace Aembit.Api;

public sealed class AuditLog
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal AuditLog(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Get an Audit Log event
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AuditLogDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAuditLogError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get an Audit Log event identified by its ID.
    /// </remarks>
    public Task<AuditLogDto> GetAuditLog(GetAuditLogRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/audit-logs/{id}"),
            [new TemplateParam("id", request.Id)],
            [],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AuditLogDto>(),
            GetAuditLogError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get a page of Audit Log events
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="AuditLogListDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetAuditLogsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Get a page of Audit Log events.
    /// </remarks>
    public Task<AuditLogListDto> GetAuditLogs(GetAuditLogsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/audit-logs"),
            [],
            [
                new Param("page", request.Page),
                new Param("per-page", request.PerPage),
                new Param("order", request.Order),
                new Param("search", request.Search),
                new Param("span-last-minutes", request.SpanLastMinutes),
                new Param("span-last-days", request.SpanLastDays),
                new Param("start-date", request.StartDate?.ToIso8601()),
                new Param("end-date", request.EndDate?.ToIso8601()),
                new Param("category", request.Category),
                new Param("severity", request.Severity),
            ],
            [new HeaderParam("X-Aembit-ResourceSet", request.XAembitResourceSet)],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<AuditLogListDto>(),
            GetAuditLogsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
