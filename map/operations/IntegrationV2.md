<!-- Generated file — do not edit; regenerated with the SDK. -->

# IntegrationV2 — operations

Accessor: `client.IntegrationV2` · Source: `src/Aembit/Api/IntegrationV2.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteIntegration2

- **Signature**: `DeleteIntegration2(DeleteIntegration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteIntegration2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteIntegration2Request` | `src/Aembit/Requests/IntegrationV2/DeleteIntegration2Request.cs` |
| `DeleteIntegration2Error` | `src/Aembit/Errors/DeleteIntegration2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetIntegration2

- **Signature**: `GetIntegration2(GetIntegration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiV2IntegrationsResponse`
- **Error**: `ApiException<GetIntegration2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIntegration2Request` | `src/Aembit/Requests/IntegrationV2/GetIntegration2Request.cs` |
| `ApiV2IntegrationsResponse` | `src/Aembit/Models/AnyOf/ApiV2IntegrationsResponse.cs` |
| `GetIntegration2Error` | `src/Aembit/Errors/GetIntegration2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetIntegrations2

- **Signature**: `GetIntegrations2(GetIntegrations2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per-page` ← `PerPage`, `filter` ← `Filter`, `order` ← `Order`
- **Returns**: `IntegrationV2DtoIntegrationListDto`
- **Error**: `ApiException<GetIntegrations2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIntegrations2Request` | `src/Aembit/Requests/IntegrationV2/GetIntegrations2Request.cs` |
| `IntegrationV2DtoIntegrationListDto` | `src/Aembit/Models/IntegrationV2DtoIntegrationListDto.cs` |
| `GetIntegrations2Error` | `src/Aembit/Errors/GetIntegrations2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PatchIntegration2

- **Signature**: `PatchIntegration2(PatchIntegration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiV2IntegrationsResponse`
- **Error**: `ApiException<PatchIntegration2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchIntegration2Request` | `src/Aembit/Requests/IntegrationV2/PatchIntegration2Request.cs` |
| `IntegrationPatchDto` | `src/Aembit/Models/IntegrationPatchDto.cs` |
| `ApiV2IntegrationsResponse` | `src/Aembit/Models/AnyOf/ApiV2IntegrationsResponse.cs` |
| `PatchIntegration2Error` | `src/Aembit/Errors/PatchIntegration2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PostIntegration2

- **Signature**: `PostIntegration2(PostIntegration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiV2IntegrationsResponse`
- **Error**: `ApiException<PostIntegration2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostIntegration2Request` | `src/Aembit/Requests/IntegrationV2/PostIntegration2Request.cs` |
| `ApiV2IntegrationsRequest` | `src/Aembit/Models/AnyOf/ApiV2IntegrationsRequest.cs` |
| `ApiV2IntegrationsResponse` | `src/Aembit/Models/AnyOf/ApiV2IntegrationsResponse.cs` |
| `PostIntegration2Error` | `src/Aembit/Errors/PostIntegration2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PutIntegration2

- **Signature**: `PutIntegration2(PutIntegration2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiV2IntegrationsResponse`
- **Error**: `ApiException<PutIntegration2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutIntegration2Request` | `src/Aembit/Requests/IntegrationV2/PutIntegration2Request.cs` |
| `ApiV2IntegrationsRequest` | `src/Aembit/Models/AnyOf/ApiV2IntegrationsRequest.cs` |
| `ApiV2IntegrationsResponse` | `src/Aembit/Models/AnyOf/ApiV2IntegrationsResponse.cs` |
| `PutIntegration2Error` | `src/Aembit/Errors/PutIntegration2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

