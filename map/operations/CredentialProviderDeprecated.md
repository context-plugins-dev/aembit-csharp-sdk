<!-- Generated file — do not edit; regenerated with the SDK. -->

# CredentialProviderDeprecated — operations

Accessor: `client.CredentialProviderDeprecated` · Source: `src/Aembit/Api/CredentialProviderDeprecated.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteCredentialProvider

- **Signature**: `DeleteCredentialProvider(DeleteCredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteCredentialProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCredentialProviderRequest` | `src/Aembit/Requests/CredentialProviderDeprecated/DeleteCredentialProviderRequest.cs` |
| `DeleteCredentialProviderError` | `src/Aembit/Errors/DeleteCredentialProviderError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetCredentialProvider

- **Signature**: `GetCredentialProvider(GetCredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `CredentialProviderUidto`
- **Error**: `ApiException<GetCredentialProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCredentialProviderRequest` | `src/Aembit/Requests/CredentialProviderDeprecated/GetCredentialProviderRequest.cs` |
| `CredentialProviderUidto` | `src/Aembit/Models/CredentialProviderUidto.cs` |
| `GetCredentialProviderError` | `src/Aembit/Errors/GetCredentialProviderError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetCredentialProviderAuthorization

- **Signature**: `GetCredentialProviderAuthorization(GetCredentialProviderAuthorizationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetCredentialProviderAuthorizationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCredentialProviderAuthorizationRequest` | `src/Aembit/Requests/CredentialProviderDeprecated/GetCredentialProviderAuthorizationRequest.cs` |
| `GetCredentialProviderAuthorizationError` | `src/Aembit/Errors/GetCredentialProviderAuthorizationError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetCredentialProviderVerification

- **Signature**: `GetCredentialProviderVerification(GetCredentialProviderVerificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `GenericResponseDto`
- **Error**: `ApiException<GetCredentialProviderVerificationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCredentialProviderVerificationRequest` | `src/Aembit/Requests/CredentialProviderDeprecated/GetCredentialProviderVerificationRequest.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |
| `GetCredentialProviderVerificationError` | `src/Aembit/Errors/GetCredentialProviderVerificationError.cs` |

### GetCredentialProviders

- **Signature**: `GetCredentialProviders(GetCredentialProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per-page` ← `PerPage`, `filter` ← `Filter`, `order` ← `Order`, `group-by` ← `GroupBy`
- **Returns**: `CredentialProviderUidtoCredentialProviderListDto`
- **Error**: `ApiException<GetCredentialProvidersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCredentialProvidersRequest` | `src/Aembit/Requests/CredentialProviderDeprecated/GetCredentialProvidersRequest.cs` |
| `CredentialProviderUidtoCredentialProviderListDto` | `src/Aembit/Models/CredentialProviderUidtoCredentialProviderListDto.cs` |
| `GetCredentialProvidersError` | `src/Aembit/Errors/GetCredentialProvidersError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PatchCredentialProvider

- **Signature**: `PatchCredentialProvider(PatchCredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `CredentialProviderUidto`
- **Error**: `ApiException<PatchCredentialProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchCredentialProviderRequest` | `src/Aembit/Requests/CredentialProviderDeprecated/PatchCredentialProviderRequest.cs` |
| `CredentialProviderPatchDto` | `src/Aembit/Models/CredentialProviderPatchDto.cs` |
| `CredentialProviderUidto` | `src/Aembit/Models/CredentialProviderUidto.cs` |
| `PatchCredentialProviderError` | `src/Aembit/Errors/PatchCredentialProviderError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PostCredentialProvider

- **Signature**: `PostCredentialProvider(PostCredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CredentialProviderUidto`
- **Error**: `ApiException<PostCredentialProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostCredentialProviderRequest` | `src/Aembit/Requests/CredentialProviderDeprecated/PostCredentialProviderRequest.cs` |
| `CredentialProviderDto` | `src/Aembit/Models/CredentialProviderDto.cs` |
| `CredentialProviderUidto` | `src/Aembit/Models/CredentialProviderUidto.cs` |
| `PostCredentialProviderError` | `src/Aembit/Errors/PostCredentialProviderError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PutCredentialProvider

- **Signature**: `PutCredentialProvider(PutCredentialProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CredentialProviderUidto`
- **Error**: `ApiException<PutCredentialProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutCredentialProviderRequest` | `src/Aembit/Requests/CredentialProviderDeprecated/PutCredentialProviderRequest.cs` |
| `CredentialProviderDto` | `src/Aembit/Models/CredentialProviderDto.cs` |
| `CredentialProviderUidto` | `src/Aembit/Models/CredentialProviderUidto.cs` |
| `PutCredentialProviderError` | `src/Aembit/Errors/PutCredentialProviderError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

