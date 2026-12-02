<!-- Generated file — do not edit; regenerated with the SDK. -->

# ContentSecurityApi — operations

Accessor: `client.ContentSecurityApi` · Source: `src/Aembit/Api/ContentSecurityApi.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteContentSecurity

- **Signature**: `DeleteContentSecurity(DeleteContentSecurityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteContentSecurityError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteContentSecurityRequest` | `src/Aembit/Requests/ContentSecurityApi/DeleteContentSecurityRequest.cs` |
| `DeleteContentSecurityError` | `src/Aembit/Errors/DeleteContentSecurityError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetContentSecurity

- **Signature**: `GetContentSecurity(GetContentSecurityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiV1ContentSecurityResponse`
- **Error**: `ApiException<GetContentSecurityError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetContentSecurityRequest` | `src/Aembit/Requests/ContentSecurityApi/GetContentSecurityRequest.cs` |
| `ApiV1ContentSecurityResponse` | `src/Aembit/Models/AnyOf/ApiV1ContentSecurityResponse.cs` |
| `GetContentSecurityError` | `src/Aembit/Errors/GetContentSecurityError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetContentSecurityList

- **Signature**: `GetContentSecurityList(GetContentSecurityListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per-page` ← `PerPage`, `filter` ← `Filter`, `order` ← `Order`, `group-by` ← `GroupBy`
- **Returns**: `ContentSecurityDtoListDto`
- **Error**: `ApiException<GetContentSecurityListError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetContentSecurityListRequest` | `src/Aembit/Requests/ContentSecurityApi/GetContentSecurityListRequest.cs` |
| `ContentSecurityDtoListDto` | `src/Aembit/Models/ContentSecurityDtoListDto.cs` |
| `GetContentSecurityListError` | `src/Aembit/Errors/GetContentSecurityListError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PatchContentSecurity

- **Signature**: `PatchContentSecurity(PatchContentSecurityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiV1ContentSecurityResponse`
- **Error**: `ApiException<PatchContentSecurityError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchContentSecurityRequest` | `src/Aembit/Requests/ContentSecurityApi/PatchContentSecurityRequest.cs` |
| `ContentSecurityPatchDto` | `src/Aembit/Models/ContentSecurityPatchDto.cs` |
| `ApiV1ContentSecurityResponse` | `src/Aembit/Models/AnyOf/ApiV1ContentSecurityResponse.cs` |
| `PatchContentSecurityError` | `src/Aembit/Errors/PatchContentSecurityError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PostContentSecurity

- **Signature**: `PostContentSecurity(PostContentSecurityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiV1ContentSecurityResponse`
- **Error**: `ApiException<PostContentSecurityError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostContentSecurityRequest` | `src/Aembit/Requests/ContentSecurityApi/PostContentSecurityRequest.cs` |
| `ApiV1ContentSecurityRequest` | `src/Aembit/Models/AnyOf/ApiV1ContentSecurityRequest.cs` |
| `ApiV1ContentSecurityResponse` | `src/Aembit/Models/AnyOf/ApiV1ContentSecurityResponse.cs` |
| `PostContentSecurityError` | `src/Aembit/Errors/PostContentSecurityError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PutContentSecurity

- **Signature**: `PutContentSecurity(PutContentSecurityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiV1ContentSecurityResponse`
- **Error**: `ApiException<PutContentSecurityError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutContentSecurityRequest` | `src/Aembit/Requests/ContentSecurityApi/PutContentSecurityRequest.cs` |
| `ApiV1ContentSecurityRequest` | `src/Aembit/Models/AnyOf/ApiV1ContentSecurityRequest.cs` |
| `ApiV1ContentSecurityResponse` | `src/Aembit/Models/AnyOf/ApiV1ContentSecurityResponse.cs` |
| `PutContentSecurityError` | `src/Aembit/Errors/PutContentSecurityError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

