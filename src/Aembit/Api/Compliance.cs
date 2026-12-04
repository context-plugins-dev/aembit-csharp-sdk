using System;
using System.Collections.Generic;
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
using Aembit.Requests.Compliance;

namespace Aembit.Api;

public sealed class Compliance
{
    private readonly RawClient _rawClient;
    private readonly Server _server;

    internal Compliance(RawClient rawClient, Server server)
    {
        _rawClient = rawClient;
        _server = server;
    }

    /// <summary>
    /// Gets global compliance settings
    /// </summary>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="IReadOnlyList{T}"/> of <see cref="SettingDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetComplianceSettingsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Gets global compliance settings which control the rules for creating access policy and other entities
    /// </remarks>
    public Task<IReadOnlyList<SettingDto>> GetComplianceSettings(RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/compliance-settings"),
            [],
            [],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<IReadOnlyList<SettingDto>>(),
            GetComplianceSettingsError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Updates a global compliance setting
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="SettingDto"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="UpdateComplianceSettingError"/> when the server returns an error response.</exception>
    public Task<SettingDto> UpdateComplianceSetting(UpdateComplianceSettingRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/api/v1/compliance-settings"),
            [],
            [],
            [new HeaderParam("Idempotency-Key", Guid.NewGuid())],
            HttpMethod.Put,
            JsonRequest.Create(request.Body),
            JsonResponse.Create<SettingDto>(),
            UpdateComplianceSettingError.Response,
            AuthScheme.None,
            requestOptions,
            cancellationToken);
}
