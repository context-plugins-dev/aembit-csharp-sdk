<!-- Generated file — do not edit; regenerated with the SDK. -->

# CredentialProviderV2 — operations

Accessor: `client.CredentialProviderV2` · Source: `src/Aembit/Api/CredentialProviderV2.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteCredentialProvider2

- **Signature**: `DeleteCredentialProvider2(DeleteCredentialProvider2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteCredentialProvider2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCredentialProvider2Request` | `src/Aembit/Requests/CredentialProviderV2/DeleteCredentialProvider2Request.cs` |
| `DeleteCredentialProvider2Error` | `src/Aembit/Errors/DeleteCredentialProvider2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetCredentialProvider2

- **Signature**: `GetCredentialProvider2(GetCredentialProvider2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiV2CredentialProvidersResponse`
- **Error**: `ApiException<GetCredentialProvider2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCredentialProvider2Request` | `src/Aembit/Requests/CredentialProviderV2/GetCredentialProvider2Request.cs` |
| `ApiV2CredentialProvidersResponse` | `src/Aembit/Models/AnyOf/ApiV2CredentialProvidersResponse.cs` |
| `GetCredentialProvider2Error` | `src/Aembit/Errors/GetCredentialProvider2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetCredentialProviderAuthorizationV2

- **Signature**: `GetCredentialProviderAuthorizationV2(GetCredentialProviderAuthorizationV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<GetCredentialProviderAuthorizationV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCredentialProviderAuthorizationV2Request` | `src/Aembit/Requests/CredentialProviderV2/GetCredentialProviderAuthorizationV2Request.cs` |
| `GetCredentialProviderAuthorizationV2Error` | `src/Aembit/Errors/GetCredentialProviderAuthorizationV2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetCredentialProviderVerificationV2

- **Signature**: `GetCredentialProviderVerificationV2(GetCredentialProviderVerificationV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `GenericResponseDto`
- **Error**: `ApiException<GetCredentialProviderVerificationV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCredentialProviderVerificationV2Request` | `src/Aembit/Requests/CredentialProviderV2/GetCredentialProviderVerificationV2Request.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |
| `GetCredentialProviderVerificationV2Error` | `src/Aembit/Errors/GetCredentialProviderVerificationV2Error.cs` |

### GetCredentialProvidersV2

- **Signature**: `GetCredentialProvidersV2(GetCredentialProvidersV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per-page` ← `PerPage`, `filter` ← `Filter`, `order` ← `Order`, `group-by` ← `GroupBy`
- **Returns**: `CredentialProviderV2DtoCredentialProviderListDto`
- **Error**: `ApiException<GetCredentialProvidersV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetCredentialProvidersV2Request` | `src/Aembit/Requests/CredentialProviderV2/GetCredentialProvidersV2Request.cs` |
| `CredentialProviderV2DtoCredentialProviderListDto` | `src/Aembit/Models/CredentialProviderV2DtoCredentialProviderListDto.cs` |
| `GetCredentialProvidersV2Error` | `src/Aembit/Errors/GetCredentialProvidersV2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PatchCredentialProviderV2

- **Signature**: `PatchCredentialProviderV2(PatchCredentialProviderV2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiV2CredentialProvidersResponse`
- **Error**: `ApiException<PatchCredentialProviderV2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchCredentialProviderV2Request` | `src/Aembit/Requests/CredentialProviderV2/PatchCredentialProviderV2Request.cs` |
| `CredentialProviderPatchDto` | `src/Aembit/Models/CredentialProviderPatchDto.cs` |
| `ApiV2CredentialProvidersResponse` | `src/Aembit/Models/AnyOf/ApiV2CredentialProvidersResponse.cs` |
| `PatchCredentialProviderV2Error` | `src/Aembit/Errors/PatchCredentialProviderV2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PostCredentialProvider2

- **Signature**: `PostCredentialProvider2(PostCredentialProvider2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiV2CredentialProvidersResponse`
- **Error**: `ApiException<PostCredentialProvider2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostCredentialProvider2Request` | `src/Aembit/Requests/CredentialProviderV2/PostCredentialProvider2Request.cs` |
| `ApiV2CredentialProvidersRequest` | `src/Aembit/Models/AnyOf/ApiV2CredentialProvidersRequest.cs` |
| `ApiV2CredentialProvidersResponse` | `src/Aembit/Models/AnyOf/ApiV2CredentialProvidersResponse.cs` |
| `PostCredentialProvider2Error` | `src/Aembit/Errors/PostCredentialProvider2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PutCredentialProvider2

- **Signature**: `PutCredentialProvider2(PutCredentialProvider2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiV2CredentialProvidersResponse`
- **Error**: `ApiException<PutCredentialProvider2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutCredentialProvider2Request` | `src/Aembit/Requests/CredentialProviderV2/PutCredentialProvider2Request.cs` |
| `ApiV2CredentialProvidersRequest` | `src/Aembit/Models/AnyOf/ApiV2CredentialProvidersRequest.cs` |
| `ApiV2CredentialProvidersResponse` | `src/Aembit/Models/AnyOf/ApiV2CredentialProvidersResponse.cs` |
| `PutCredentialProvider2Error` | `src/Aembit/Errors/PutCredentialProvider2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

