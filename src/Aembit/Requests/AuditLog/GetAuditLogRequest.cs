using System;

namespace Aembit.Requests.AuditLog;

/// <summary>
/// The inputs of the GetAuditLog operation.
/// </summary>
public sealed record GetAuditLogRequest
{
    /// <summary>
    /// ID of Audit Log
    /// </summary>
    public required Guid Id { get; init; }

    public Guid? XAembitResourceSet { get; init; }
}
