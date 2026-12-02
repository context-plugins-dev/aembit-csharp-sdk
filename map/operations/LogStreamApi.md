<!-- Generated file — do not edit; regenerated with the SDK. -->

# LogStreamApi — operations

Accessor: `client.LogStreamApi` · Source: `src/Aembit/Api/LogStreamApi.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteLogStream

- **Signature**: `DeleteLogStream(DeleteLogStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteLogStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteLogStreamRequest` | `src/Aembit/Requests/LogStreamApi/DeleteLogStreamRequest.cs` |
| `DeleteLogStreamError` | `src/Aembit/Errors/DeleteLogStreamError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetLogStream

- **Signature**: `GetLogStream(GetLogStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiV1LogStreamsResponse`
- **Error**: `ApiException<GetLogStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLogStreamRequest` | `src/Aembit/Requests/LogStreamApi/GetLogStreamRequest.cs` |
| `ApiV1LogStreamsResponse` | `src/Aembit/Models/AnyOf/ApiV1LogStreamsResponse.cs` |
| `GetLogStreamError` | `src/Aembit/Errors/GetLogStreamError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetLogStreams

- **Signature**: `GetLogStreams(GetLogStreamsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per-page` ← `PerPage`, `filter` ← `Filter`, `order` ← `Order`
- **Returns**: `LogStreamListDto`
- **Error**: `ApiException<GetLogStreamsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetLogStreamsRequest` | `src/Aembit/Requests/LogStreamApi/GetLogStreamsRequest.cs` |
| `LogStreamListDto` | `src/Aembit/Models/LogStreamListDto.cs` |
| `GetLogStreamsError` | `src/Aembit/Errors/GetLogStreamsError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PatchLogStream

- **Signature**: `PatchLogStream(PatchLogStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiV1LogStreamsResponse`
- **Error**: `ApiException<PatchLogStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchLogStreamRequest` | `src/Aembit/Requests/LogStreamApi/PatchLogStreamRequest.cs` |
| `LogStreamPatchDto` | `src/Aembit/Models/LogStreamPatchDto.cs` |
| `ApiV1LogStreamsResponse` | `src/Aembit/Models/AnyOf/ApiV1LogStreamsResponse.cs` |
| `PatchLogStreamError` | `src/Aembit/Errors/PatchLogStreamError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PostLogStream

- **Signature**: `PostLogStream(PostLogStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiV1LogStreamsResponse`
- **Error**: `ApiException<PostLogStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostLogStreamRequest` | `src/Aembit/Requests/LogStreamApi/PostLogStreamRequest.cs` |
| `ApiV1LogStreamsRequest` | `src/Aembit/Models/AnyOf/ApiV1LogStreamsRequest.cs` |
| `ApiV1LogStreamsResponse` | `src/Aembit/Models/AnyOf/ApiV1LogStreamsResponse.cs` |
| `PostLogStreamError` | `src/Aembit/Errors/PostLogStreamError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PutLogStream

- **Signature**: `PutLogStream(PutLogStreamRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiV1LogStreamsResponse`
- **Error**: `ApiException<PutLogStreamError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutLogStreamRequest` | `src/Aembit/Requests/LogStreamApi/PutLogStreamRequest.cs` |
| `ApiV1LogStreamsRequest` | `src/Aembit/Models/AnyOf/ApiV1LogStreamsRequest.cs` |
| `ApiV1LogStreamsResponse` | `src/Aembit/Models/AnyOf/ApiV1LogStreamsResponse.cs` |
| `PutLogStreamError` | `src/Aembit/Errors/PutLogStreamError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

