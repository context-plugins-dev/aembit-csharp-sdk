<!-- Generated file — do not edit; regenerated with the SDK. -->

# TrustProvider — operations

Accessor: `client.TrustProvider` · Source: `src/Aembit/Api/TrustProvider.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteTrustProvider

- **Signature**: `DeleteTrustProvider(DeleteTrustProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteTrustProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTrustProviderRequest` | `src/Aembit/Requests/TrustProvider/DeleteTrustProviderRequest.cs` |
| `DeleteTrustProviderError` | `src/Aembit/Errors/DeleteTrustProviderError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetTrustProvider

- **Signature**: `GetTrustProvider(GetTrustProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `TrustProviderDto`
- **Error**: `ApiException<GetTrustProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTrustProviderRequest` | `src/Aembit/Requests/TrustProvider/GetTrustProviderRequest.cs` |
| `TrustProviderDto` | `src/Aembit/Models/TrustProviderDto.cs` |
| `GetTrustProviderError` | `src/Aembit/Errors/GetTrustProviderError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetTrustProviders

- **Signature**: `GetTrustProviders(GetTrustProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per-page` ← `PerPage`, `filter` ← `Filter`, `order` ← `Order`, `group-by` ← `GroupBy`, `active` ← `Active`
- **Returns**: `TrustProviderListDto`
- **Error**: `ApiException<GetTrustProvidersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTrustProvidersRequest` | `src/Aembit/Requests/TrustProvider/GetTrustProvidersRequest.cs` |
| `TrustProviderListDto` | `src/Aembit/Models/TrustProviderListDto.cs` |
| `GetTrustProvidersError` | `src/Aembit/Errors/GetTrustProvidersError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PatchTrustProvider

- **Signature**: `PatchTrustProvider(PatchTrustProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `TrustProviderDto`
- **Error**: `ApiException<PatchTrustProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchTrustProviderRequest` | `src/Aembit/Requests/TrustProvider/PatchTrustProviderRequest.cs` |
| `TrustProviderPatchDto` | `src/Aembit/Models/TrustProviderPatchDto.cs` |
| `TrustProviderDto` | `src/Aembit/Models/TrustProviderDto.cs` |
| `PatchTrustProviderError` | `src/Aembit/Errors/PatchTrustProviderError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PostTrustProvider

- **Signature**: `PostTrustProvider(PostTrustProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `TrustProviderDto`
- **Error**: `ApiException<PostTrustProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostTrustProviderRequest` | `src/Aembit/Requests/TrustProvider/PostTrustProviderRequest.cs` |
| `TrustProviderDto` | `src/Aembit/Models/TrustProviderDto.cs` |
| `PostTrustProviderError` | `src/Aembit/Errors/PostTrustProviderError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PutTrustProvider

- **Signature**: `PutTrustProvider(PutTrustProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `TrustProviderDto`
- **Error**: `ApiException<PutTrustProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutTrustProviderRequest` | `src/Aembit/Requests/TrustProvider/PutTrustProviderRequest.cs` |
| `TrustProviderDto` | `src/Aembit/Models/TrustProviderDto.cs` |
| `PutTrustProviderError` | `src/Aembit/Errors/PutTrustProviderError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

