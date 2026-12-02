<!-- Generated file — do not edit; regenerated with the SDK. -->

# AuditLog — operations

Accessor: `client.AuditLog` · Source: `src/Aembit/Api/AuditLog.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetAuditLog

- **Signature**: `GetAuditLog(GetAuditLogRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AuditLogDto`
- **Error**: `ApiException<GetAuditLogError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAuditLogRequest` | `src/Aembit/Requests/AuditLog/GetAuditLogRequest.cs` |
| `AuditLogDto` | `src/Aembit/Models/AuditLogDto.cs` |
| `GetAuditLogError` | `src/Aembit/Errors/GetAuditLogError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetAuditLogs

- **Signature**: `GetAuditLogs(GetAuditLogsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per-page` ← `PerPage`, `order` ← `Order`, `search` ← `Search`, `span-last-minutes` ← `SpanLastMinutes`, `span-last-days` ← `SpanLastDays`, `start-date` ← `StartDate`, `end-date` ← `EndDate`, `category` ← `Category`, `severity` ← `Severity`
- **Returns**: `AuditLogListDto`
- **Error**: `ApiException<GetAuditLogsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAuditLogsRequest` | `src/Aembit/Requests/AuditLog/GetAuditLogsRequest.cs` |
| `AuditLogListDto` | `src/Aembit/Models/AuditLogListDto.cs` |
| `GetAuditLogsError` | `src/Aembit/Errors/GetAuditLogsError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

