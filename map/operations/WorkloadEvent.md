<!-- Generated file — do not edit; regenerated with the SDK. -->

# WorkloadEvent — operations

Accessor: `client.WorkloadEvent` · Source: `src/Aembit/Api/WorkloadEvent.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetWorkloadEvent

- **Signature**: `GetWorkloadEvent(GetWorkloadEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `EventDto`
- **Error**: `ApiException<GetWorkloadEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWorkloadEventRequest` | `src/Aembit/Requests/WorkloadEvent/GetWorkloadEventRequest.cs` |
| `EventDto` | `src/Aembit/Models/EventDto.cs` |
| `GetWorkloadEventError` | `src/Aembit/Errors/GetWorkloadEventError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetWorkloadEvents

- **Signature**: `GetWorkloadEvents(GetWorkloadEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per-page` ← `PerPage`, `order` ← `Order`, `search` ← `Search`, `span-last-minutes` ← `SpanLastMinutes`, `span-last-hours` ← `SpanLastHours`, `start-date` ← `StartDate`, `end-date` ← `EndDate`, `application-protocol` ← `ApplicationProtocol`, `severity` ← `Severity`, `source-workload` ← `SourceWorkload`, `target-workload` ← `TargetWorkload`, `user-id` ← `UserId`
- **Returns**: `EventListDto`
- **Error**: `ApiException<GetWorkloadEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetWorkloadEventsRequest` | `src/Aembit/Requests/WorkloadEvent/GetWorkloadEventsRequest.cs` |
| `EventListDto` | `src/Aembit/Models/EventListDto.cs` |
| `GetWorkloadEventsError` | `src/Aembit/Errors/GetWorkloadEventsError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

