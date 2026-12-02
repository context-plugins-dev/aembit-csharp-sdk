<!-- Generated file — do not edit; regenerated with the SDK. -->

# TrustProviderSecret — operations

Accessor: `client.TrustProviderSecret` · Source: `src/Aembit/Api/TrustProviderSecret.cs` · 4 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteTrustProviderSecret

- **Signature**: `DeleteTrustProviderSecret(DeleteTrustProviderSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TpId`, `SecretId`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteTrustProviderSecretError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteTrustProviderSecretRequest` | `src/Aembit/Requests/TrustProviderSecret/DeleteTrustProviderSecretRequest.cs` |
| `DeleteTrustProviderSecretError` | `src/Aembit/Errors/DeleteTrustProviderSecretError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetTrustProviderSecret

- **Signature**: `GetTrustProviderSecret(GetTrustProviderSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TpId`, `SecretId`
- **Returns**: `TrustProviderDto`
- **Error**: `ApiException<GetTrustProviderSecretError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTrustProviderSecretRequest` | `src/Aembit/Requests/TrustProviderSecret/GetTrustProviderSecretRequest.cs` |
| `TrustProviderDto` | `src/Aembit/Models/TrustProviderDto.cs` |
| `GetTrustProviderSecretError` | `src/Aembit/Errors/GetTrustProviderSecretError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetTrustProvidersSecrets

- **Signature**: `GetTrustProvidersSecrets(GetTrustProvidersSecretsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TpId`
- **Query params (wire ← C#)**: `page` ← `Page`, `per-page` ← `PerPage`, `filter` ← `Filter`, `order` ← `Order`
- **Returns**: `TrustProviderSecretDtoListDto`
- **Error**: `ApiException<GetTrustProvidersSecretsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetTrustProvidersSecretsRequest` | `src/Aembit/Requests/TrustProviderSecret/GetTrustProvidersSecretsRequest.cs` |
| `TrustProviderSecretDtoListDto` | `src/Aembit/Models/TrustProviderSecretDtoListDto.cs` |
| `GetTrustProvidersSecretsError` | `src/Aembit/Errors/GetTrustProvidersSecretsError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PostTrustProviderSecret

- **Signature**: `PostTrustProviderSecret(PostTrustProviderSecretRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `TpId`
- **Returns**: `TrustProviderSecretDto`
- **Error**: `ApiException<PostTrustProviderSecretError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostTrustProviderSecretRequest` | `src/Aembit/Requests/TrustProviderSecret/PostTrustProviderSecretRequest.cs` |
| `TrustProviderSecretSlimDto` | `src/Aembit/Models/TrustProviderSecretSlimDto.cs` |
| `TrustProviderSecretDto` | `src/Aembit/Models/TrustProviderSecretDto.cs` |
| `PostTrustProviderSecretError` | `src/Aembit/Errors/PostTrustProviderSecretError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

