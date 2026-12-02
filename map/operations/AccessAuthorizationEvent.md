<!-- Generated file — do not edit; regenerated with the SDK. -->

# AccessAuthorizationEvent — operations

Accessor: `client.AccessAuthorizationEvent` · Source: `src/Aembit/Api/AccessAuthorizationEvent.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetAccessAuthorizationEvent

- **Signature**: `GetAccessAuthorizationEvent(GetAccessAuthorizationEventRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AuthorizationEventDto`
- **Error**: `ApiException<GetAccessAuthorizationEventError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccessAuthorizationEventRequest` | `src/Aembit/Requests/AccessAuthorizationEvent/GetAccessAuthorizationEventRequest.cs` |
| `AuthorizationEventDto` | `src/Aembit/Models/AuthorizationEventDto.cs` |
| `GetAccessAuthorizationEventError` | `src/Aembit/Errors/GetAccessAuthorizationEventError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetAccessAuthorizationEvents

- **Signature**: `GetAccessAuthorizationEvents(GetAccessAuthorizationEventsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per-page` ← `PerPage`, `order` ← `Order`, `search` ← `Search`, `span-last-minutes` ← `SpanLastMinutes`, `span-last-hours` ← `SpanLastHours`, `start-date` ← `StartDate`, `end-date` ← `EndDate`, `severity` ← `Severity`, `event-type` ← `EventType`
- **Returns**: `AuthorizationEventListDto`
- **Error**: `ApiException<GetAccessAuthorizationEventsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccessAuthorizationEventsRequest` | `src/Aembit/Requests/AccessAuthorizationEvent/GetAccessAuthorizationEventsRequest.cs` |
| `AuthorizationEventListDto` | `src/Aembit/Models/AuthorizationEventListDto.cs` |
| `GetAccessAuthorizationEventsError` | `src/Aembit/Errors/GetAccessAuthorizationEventsError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

