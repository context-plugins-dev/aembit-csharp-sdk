<!-- Generated file — do not edit; regenerated with the SDK. -->

# SsoIdentityProvider — operations

Accessor: `client.SsoIdentityProvider` · Source: `src/Aembit/Api/SsoIdentityProvider.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteIdentityProvider

- **Signature**: `DeleteIdentityProvider(DeleteIdentityProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteIdentityProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteIdentityProviderRequest` | `src/Aembit/Requests/SsoIdentityProvider/DeleteIdentityProviderRequest.cs` |
| `DeleteIdentityProviderError` | `src/Aembit/Errors/DeleteIdentityProviderError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetIdentityProvider

- **Signature**: `GetIdentityProvider(GetIdentityProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiV1SsoIdpsResponse`
- **Error**: `ApiException<GetIdentityProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIdentityProviderRequest` | `src/Aembit/Requests/SsoIdentityProvider/GetIdentityProviderRequest.cs` |
| `ApiV1SsoIdpsResponse` | `src/Aembit/Models/AnyOf/ApiV1SsoIdpsResponse.cs` |
| `GetIdentityProviderError` | `src/Aembit/Errors/GetIdentityProviderError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetIdentityProviderVerification

- **Signature**: `GetIdentityProviderVerification(GetIdentityProviderVerificationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `GenericResponseDto`
- **Error**: `ApiException<GetIdentityProviderVerificationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIdentityProviderVerificationRequest` | `src/Aembit/Requests/SsoIdentityProvider/GetIdentityProviderVerificationRequest.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |
| `GetIdentityProviderVerificationError` | `src/Aembit/Errors/GetIdentityProviderVerificationError.cs` |

### GetIdentityProviders

- **Signature**: `GetIdentityProviders(GetIdentityProvidersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per-page` ← `PerPage`, `filter` ← `Filter`, `order` ← `Order`, `group-by` ← `GroupBy`
- **Returns**: `SsoIdentityProviderDtoListDto`
- **Error**: `ApiException<GetIdentityProvidersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetIdentityProvidersRequest` | `src/Aembit/Requests/SsoIdentityProvider/GetIdentityProvidersRequest.cs` |
| `SsoIdentityProviderDtoListDto` | `src/Aembit/Models/SsoIdentityProviderDtoListDto.cs` |
| `GetIdentityProvidersError` | `src/Aembit/Errors/GetIdentityProvidersError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PatchIdentityProvider

- **Signature**: `PatchIdentityProvider(PatchIdentityProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiV1SsoIdpsResponse`
- **Error**: `ApiException<PatchIdentityProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchIdentityProviderRequest` | `src/Aembit/Requests/SsoIdentityProvider/PatchIdentityProviderRequest.cs` |
| `SsoIdentityProviderPatchDto` | `src/Aembit/Models/SsoIdentityProviderPatchDto.cs` |
| `ApiV1SsoIdpsResponse` | `src/Aembit/Models/AnyOf/ApiV1SsoIdpsResponse.cs` |
| `PatchIdentityProviderError` | `src/Aembit/Errors/PatchIdentityProviderError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PostIdentityProvider

- **Signature**: `PostIdentityProvider(PostIdentityProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiV1SsoIdpsResponse`
- **Error**: `ApiException<PostIdentityProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostIdentityProviderRequest` | `src/Aembit/Requests/SsoIdentityProvider/PostIdentityProviderRequest.cs` |
| `ApiV1SsoIdpsRequest` | `src/Aembit/Models/AnyOf/ApiV1SsoIdpsRequest.cs` |
| `ApiV1SsoIdpsResponse` | `src/Aembit/Models/AnyOf/ApiV1SsoIdpsResponse.cs` |
| `PostIdentityProviderError` | `src/Aembit/Errors/PostIdentityProviderError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PutIdentityProvider

- **Signature**: `PutIdentityProvider(PutIdentityProviderRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiV1SsoIdpsResponse`
- **Error**: `ApiException<PutIdentityProviderError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutIdentityProviderRequest` | `src/Aembit/Requests/SsoIdentityProvider/PutIdentityProviderRequest.cs` |
| `ApiV1SsoIdpsRequest` | `src/Aembit/Models/AnyOf/ApiV1SsoIdpsRequest.cs` |
| `ApiV1SsoIdpsResponse` | `src/Aembit/Models/AnyOf/ApiV1SsoIdpsResponse.cs` |
| `PutIdentityProviderError` | `src/Aembit/Errors/PutIdentityProviderError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

