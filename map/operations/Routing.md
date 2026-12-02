<!-- Generated file — do not edit; regenerated with the SDK. -->

# Routing — operations

Accessor: `client.Routing` · Source: `src/Aembit/Api/Routing.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetRouting

- **Signature**: `GetRouting(GetRoutingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `RoutingDto`
- **Error**: `ApiException<GetRoutingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 403, 404] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRoutingRequest` | `src/Aembit/Requests/Routing/GetRoutingRequest.cs` |
| `RoutingDto` | `src/Aembit/Models/RoutingDto.cs` |
| `GetRoutingError` | `src/Aembit/Errors/GetRoutingError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetRoutings

- **Signature**: `GetRoutings(GetRoutingsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per-page` ← `PerPage`, `filter` ← `Filter`, `order` ← `Order`, `group-by` ← `GroupBy`
- **Returns**: `RoutingDtoListDto`
- **Error**: `ApiException<GetRoutingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetRoutingsRequest` | `src/Aembit/Requests/Routing/GetRoutingsRequest.cs` |
| `RoutingDtoListDto` | `src/Aembit/Models/RoutingDtoListDto.cs` |
| `GetRoutingsError` | `src/Aembit/Errors/GetRoutingsError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PatchRouting

- **Signature**: `PatchRouting(PatchRoutingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `RoutingDto`
- **Error**: `ApiException<PatchRoutingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchRoutingRequest` | `src/Aembit/Requests/Routing/PatchRoutingRequest.cs` |
| `RoutingPatchDto` | `src/Aembit/Models/RoutingPatchDto.cs` |
| `RoutingDto` | `src/Aembit/Models/RoutingDto.cs` |
| `PatchRoutingError` | `src/Aembit/Errors/PatchRoutingError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PostRouting

- **Signature**: `PostRouting(PostRoutingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `RoutingDto`
- **Error**: `ApiException<PostRoutingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 403] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostRoutingRequest` | `src/Aembit/Requests/Routing/PostRoutingRequest.cs` |
| `RoutingDto` | `src/Aembit/Models/RoutingDto.cs` |
| `PostRoutingError` | `src/Aembit/Errors/PostRoutingError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PutRouting

- **Signature**: `PutRouting(PutRoutingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `RoutingDto`
- **Error**: `ApiException<PutRoutingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutRoutingRequest` | `src/Aembit/Requests/Routing/PutRoutingRequest.cs` |
| `RoutingDto` | `src/Aembit/Models/RoutingDto.cs` |
| `PutRoutingError` | `src/Aembit/Errors/PutRoutingError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

