<!-- Generated file — do not edit; regenerated with the SDK. -->

# IntegrationApi — operations

Accessor: `client.IntegrationApi` · Source: `src/Aembit/Api/IntegrationApi.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteIntegration

- **Signature**: `DeleteIntegration(DeleteIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteIntegrationRequest` | `src/Aembit/Requests/IntegrationApi/DeleteIntegrationRequest.cs` |
| `DeleteIntegrationError` | `src/Aembit/Errors/DeleteIntegrationError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetIntegration

- **Signature**: `GetIntegration(GetIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IntegrationDto`
- **Error**: `ApiException<GetIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIntegrationRequest` | `src/Aembit/Requests/IntegrationApi/GetIntegrationRequest.cs` |
| `IntegrationDto` | `src/Aembit/Models/IntegrationDto.cs` |
| `GetIntegrationError` | `src/Aembit/Errors/GetIntegrationError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetIntegrations

- **Signature**: `GetIntegrations(GetIntegrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per-page` ← `PerPage`, `filter` ← `Filter`, `order` ← `Order`
- **Returns**: `IntegrationDtoIntegrationListDto`
- **Error**: `ApiException<GetIntegrationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIntegrationsRequest` | `src/Aembit/Requests/IntegrationApi/GetIntegrationsRequest.cs` |
| `IntegrationDtoIntegrationListDto` | `src/Aembit/Models/IntegrationDtoIntegrationListDto.cs` |
| `GetIntegrationsError` | `src/Aembit/Errors/GetIntegrationsError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PatchIntegration

- **Signature**: `PatchIntegration(PatchIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `IntegrationDto`
- **Error**: `ApiException<PatchIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchIntegrationRequest` | `src/Aembit/Requests/IntegrationApi/PatchIntegrationRequest.cs` |
| `IntegrationPatchDto` | `src/Aembit/Models/IntegrationPatchDto.cs` |
| `IntegrationDto` | `src/Aembit/Models/IntegrationDto.cs` |
| `PatchIntegrationError` | `src/Aembit/Errors/PatchIntegrationError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PostIntegration

- **Signature**: `PostIntegration(PostIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IntegrationDto`
- **Error**: `ApiException<PostIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostIntegrationRequest` | `src/Aembit/Requests/IntegrationApi/PostIntegrationRequest.cs` |
| `IntegrationDto` | `src/Aembit/Models/IntegrationDto.cs` |
| `PostIntegrationError` | `src/Aembit/Errors/PostIntegrationError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PutIntegration

- **Signature**: `PutIntegration(PutIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IntegrationDto`
- **Error**: `ApiException<PutIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutIntegrationRequest` | `src/Aembit/Requests/IntegrationApi/PutIntegrationRequest.cs` |
| `IntegrationDto` | `src/Aembit/Models/IntegrationDto.cs` |
| `PutIntegrationError` | `src/Aembit/Errors/PutIntegrationError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

