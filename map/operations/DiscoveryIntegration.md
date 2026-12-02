<!-- Generated file — do not edit; regenerated with the SDK. -->

# DiscoveryIntegration — operations

Accessor: `client.DiscoveryIntegration` · Source: `src/Aembit/Api/DiscoveryIntegration.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteDiscoveryIntegration

- **Signature**: `DeleteDiscoveryIntegration(DeleteDiscoveryIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteDiscoveryIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteDiscoveryIntegrationRequest` | `src/Aembit/Requests/DiscoveryIntegration/DeleteDiscoveryIntegrationRequest.cs` |
| `DeleteDiscoveryIntegrationError` | `src/Aembit/Errors/DeleteDiscoveryIntegrationError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetDiscoveryIntegration

- **Signature**: `GetDiscoveryIntegration(GetDiscoveryIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DiscoveryIntegrationDto`
- **Error**: `ApiException<GetDiscoveryIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDiscoveryIntegrationRequest` | `src/Aembit/Requests/DiscoveryIntegration/GetDiscoveryIntegrationRequest.cs` |
| `DiscoveryIntegrationDto` | `src/Aembit/Models/DiscoveryIntegrationDto.cs` |
| `GetDiscoveryIntegrationError` | `src/Aembit/Errors/GetDiscoveryIntegrationError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetDiscoveryIntegrations

- **Signature**: `GetDiscoveryIntegrations(GetDiscoveryIntegrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per-page` ← `PerPage`, `filter` ← `Filter`, `order` ← `Order`
- **Returns**: `DiscoveryIntegrationListDto`
- **Error**: `ApiException<GetDiscoveryIntegrationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetDiscoveryIntegrationsRequest` | `src/Aembit/Requests/DiscoveryIntegration/GetDiscoveryIntegrationsRequest.cs` |
| `DiscoveryIntegrationListDto` | `src/Aembit/Models/DiscoveryIntegrationListDto.cs` |
| `GetDiscoveryIntegrationsError` | `src/Aembit/Errors/GetDiscoveryIntegrationsError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PatchDiscoveryIntegration

- **Signature**: `PatchDiscoveryIntegration(PatchDiscoveryIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `DiscoveryIntegrationDto`
- **Error**: `ApiException<PatchDiscoveryIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchDiscoveryIntegrationRequest` | `src/Aembit/Requests/DiscoveryIntegration/PatchDiscoveryIntegrationRequest.cs` |
| `DiscoveryIntegrationPatchDto` | `src/Aembit/Models/DiscoveryIntegrationPatchDto.cs` |
| `DiscoveryIntegrationDto` | `src/Aembit/Models/DiscoveryIntegrationDto.cs` |
| `PatchDiscoveryIntegrationError` | `src/Aembit/Errors/PatchDiscoveryIntegrationError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PostDiscoveryIntegration

- **Signature**: `PostDiscoveryIntegration(PostDiscoveryIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DiscoveryIntegrationDto`
- **Error**: `ApiException<PostDiscoveryIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostDiscoveryIntegrationRequest` | `src/Aembit/Requests/DiscoveryIntegration/PostDiscoveryIntegrationRequest.cs` |
| `DiscoveryIntegrationDto` | `src/Aembit/Models/DiscoveryIntegrationDto.cs` |
| `PostDiscoveryIntegrationError` | `src/Aembit/Errors/PostDiscoveryIntegrationError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PutDiscoveryIntegration

- **Signature**: `PutDiscoveryIntegration(PutDiscoveryIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `DiscoveryIntegrationDto`
- **Error**: `ApiException<PutDiscoveryIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutDiscoveryIntegrationRequest` | `src/Aembit/Requests/DiscoveryIntegration/PutDiscoveryIntegrationRequest.cs` |
| `DiscoveryIntegrationDto` | `src/Aembit/Models/DiscoveryIntegrationDto.cs` |
| `PutDiscoveryIntegrationError` | `src/Aembit/Errors/PutDiscoveryIntegrationError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

