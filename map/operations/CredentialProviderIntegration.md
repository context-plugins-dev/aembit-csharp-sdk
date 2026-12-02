<!-- Generated file — do not edit; regenerated with the SDK. -->

# CredentialProviderIntegration — operations

Accessor: `client.CredentialProviderIntegration` · Source: `src/Aembit/Api/CredentialProviderIntegration.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteCredentialProviderIntegration

- **Signature**: `DeleteCredentialProviderIntegration(DeleteCredentialProviderIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteCredentialProviderIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCredentialProviderIntegrationRequest` | `src/Aembit/Requests/CredentialProviderIntegration/DeleteCredentialProviderIntegrationRequest.cs` |
| `DeleteCredentialProviderIntegrationError` | `src/Aembit/Errors/DeleteCredentialProviderIntegrationError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetCredentialProviderIntegration

- **Signature**: `GetCredentialProviderIntegration(GetCredentialProviderIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiV1CredentialIntegrationsResponse`
- **Error**: `ApiException<GetCredentialProviderIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCredentialProviderIntegrationRequest` | `src/Aembit/Requests/CredentialProviderIntegration/GetCredentialProviderIntegrationRequest.cs` |
| `ApiV1CredentialIntegrationsResponse` | `src/Aembit/Models/AnyOf/ApiV1CredentialIntegrationsResponse.cs` |
| `GetCredentialProviderIntegrationError` | `src/Aembit/Errors/GetCredentialProviderIntegrationError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetCredentialProviderIntegrationList

- **Signature**: `GetCredentialProviderIntegrationList(GetCredentialProviderIntegrationListRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Type`
- **Returns**: `IReadOnlyList<GuidStringKeyValuePairDto>`
- **Error**: `ApiException<GetCredentialProviderIntegrationListError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCredentialProviderIntegrationListRequest` | `src/Aembit/Requests/CredentialProviderIntegration/GetCredentialProviderIntegrationListRequest.cs` |
| `CredentialProviderIntegrationType` | `src/Aembit/Models/Enums/CredentialProviderIntegrationType.cs` |
| `GuidStringKeyValuePairDto` | `src/Aembit/Models/GuidStringKeyValuePairDto.cs` |
| `GetCredentialProviderIntegrationListError` | `src/Aembit/Errors/GetCredentialProviderIntegrationListError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetCredentialProviderIntegrations

- **Signature**: `GetCredentialProviderIntegrations(GetCredentialProviderIntegrationsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per-page` ← `PerPage`, `filter` ← `Filter`, `order` ← `Order`, `group-by` ← `GroupBy`
- **Returns**: `ListCredentialProviderIntegrationDtoListDto`
- **Error**: `ApiException<GetCredentialProviderIntegrationsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCredentialProviderIntegrationsRequest` | `src/Aembit/Requests/CredentialProviderIntegration/GetCredentialProviderIntegrationsRequest.cs` |
| `ListCredentialProviderIntegrationDtoListDto` | `src/Aembit/Models/ListCredentialProviderIntegrationDtoListDto.cs` |
| `GetCredentialProviderIntegrationsError` | `src/Aembit/Errors/GetCredentialProviderIntegrationsError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PatchCredentialProviderIntegration

- **Signature**: `PatchCredentialProviderIntegration(PatchCredentialProviderIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiV1CredentialIntegrationsResponse`
- **Error**: `ApiException<PatchCredentialProviderIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchCredentialProviderIntegrationRequest` | `src/Aembit/Requests/CredentialProviderIntegration/PatchCredentialProviderIntegrationRequest.cs` |
| `CredentialProviderIntegrationPatchDto` | `src/Aembit/Models/CredentialProviderIntegrationPatchDto.cs` |
| `ApiV1CredentialIntegrationsResponse` | `src/Aembit/Models/AnyOf/ApiV1CredentialIntegrationsResponse.cs` |
| `PatchCredentialProviderIntegrationError` | `src/Aembit/Errors/PatchCredentialProviderIntegrationError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PostCredentialProviderIntegration

- **Signature**: `PostCredentialProviderIntegration(PostCredentialProviderIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiV1CredentialIntegrationsResponse`
- **Error**: `ApiException<PostCredentialProviderIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostCredentialProviderIntegrationRequest` | `src/Aembit/Requests/CredentialProviderIntegration/PostCredentialProviderIntegrationRequest.cs` |
| `ApiV1CredentialIntegrationsRequest` | `src/Aembit/Models/AnyOf/ApiV1CredentialIntegrationsRequest.cs` |
| `ApiV1CredentialIntegrationsResponse` | `src/Aembit/Models/AnyOf/ApiV1CredentialIntegrationsResponse.cs` |
| `PostCredentialProviderIntegrationError` | `src/Aembit/Errors/PostCredentialProviderIntegrationError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PutCredentialProviderIntegration

- **Signature**: `PutCredentialProviderIntegration(PutCredentialProviderIntegrationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiV1CredentialIntegrationsResponse`
- **Error**: `ApiException<PutCredentialProviderIntegrationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutCredentialProviderIntegrationRequest` | `src/Aembit/Requests/CredentialProviderIntegration/PutCredentialProviderIntegrationRequest.cs` |
| `ApiV1CredentialIntegrationsRequest` | `src/Aembit/Models/AnyOf/ApiV1CredentialIntegrationsRequest.cs` |
| `ApiV1CredentialIntegrationsResponse` | `src/Aembit/Models/AnyOf/ApiV1CredentialIntegrationsResponse.cs` |
| `PutCredentialProviderIntegrationError` | `src/Aembit/Errors/PutCredentialProviderIntegrationError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

