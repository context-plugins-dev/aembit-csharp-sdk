<!-- Generated file — do not edit; regenerated with the SDK. -->

# ServerWorkload — operations

Accessor: `client.ServerWorkload` · Source: `src/Aembit/Api/ServerWorkload.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteServerWorkload

- **Signature**: `DeleteServerWorkload(DeleteServerWorkloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteServerWorkloadError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteServerWorkloadRequest` | `src/Aembit/Requests/ServerWorkload/DeleteServerWorkloadRequest.cs` |
| `DeleteServerWorkloadError` | `src/Aembit/Errors/DeleteServerWorkloadError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetServerWorkload

- **Signature**: `GetServerWorkload(GetServerWorkloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ServerWorkloadExternalDto`
- **Error**: `ApiException<GetServerWorkloadError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetServerWorkloadRequest` | `src/Aembit/Requests/ServerWorkload/GetServerWorkloadRequest.cs` |
| `ServerWorkloadExternalDto` | `src/Aembit/Models/ServerWorkloadExternalDto.cs` |
| `GetServerWorkloadError` | `src/Aembit/Errors/GetServerWorkloadError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetServerWorkloads

- **Signature**: `GetServerWorkloads(GetServerWorkloadsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per-page` ← `PerPage`, `filter` ← `Filter`, `order` ← `Order`, `group-by` ← `GroupBy`
- **Returns**: `ServerWorkloadListDto`
- **Error**: `ApiException<GetServerWorkloadsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetServerWorkloadsRequest` | `src/Aembit/Requests/ServerWorkload/GetServerWorkloadsRequest.cs` |
| `ServerWorkloadListDto` | `src/Aembit/Models/ServerWorkloadListDto.cs` |
| `GetServerWorkloadsError` | `src/Aembit/Errors/GetServerWorkloadsError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PatchServerWorkload

- **Signature**: `PatchServerWorkload(PatchServerWorkloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ServerWorkloadExternalDto`
- **Error**: `ApiException<PatchServerWorkloadError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchServerWorkloadRequest` | `src/Aembit/Requests/ServerWorkload/PatchServerWorkloadRequest.cs` |
| `EntityPatchDto` | `src/Aembit/Models/EntityPatchDto.cs` |
| `ServerWorkloadExternalDto` | `src/Aembit/Models/ServerWorkloadExternalDto.cs` |
| `PatchServerWorkloadError` | `src/Aembit/Errors/PatchServerWorkloadError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PostServerWorkload

- **Signature**: `PostServerWorkload(PostServerWorkloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ServerWorkloadExternalDto`
- **Error**: `ApiException<PostServerWorkloadError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostServerWorkloadRequest` | `src/Aembit/Requests/ServerWorkload/PostServerWorkloadRequest.cs` |
| `ServerWorkloadExternalDto` | `src/Aembit/Models/ServerWorkloadExternalDto.cs` |
| `PostServerWorkloadError` | `src/Aembit/Errors/PostServerWorkloadError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PutServerWorkload

- **Signature**: `PutServerWorkload(PutServerWorkloadRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ServerWorkloadExternalDto`
- **Error**: `ApiException<PutServerWorkloadError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutServerWorkloadRequest` | `src/Aembit/Requests/ServerWorkload/PutServerWorkloadRequest.cs` |
| `ServerWorkloadExternalDto` | `src/Aembit/Models/ServerWorkloadExternalDto.cs` |
| `PutServerWorkloadError` | `src/Aembit/Errors/PutServerWorkloadError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

