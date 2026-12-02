<!-- Generated file — do not edit; regenerated with the SDK. -->

# StandaloneCertificateAuthority — operations

Accessor: `client.StandaloneCertificateAuthority` · Source: `src/Aembit/Api/StandaloneCertificateAuthority.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteStandaloneCertificateAuthority

- **Signature**: `DeleteStandaloneCertificateAuthority(DeleteStandaloneCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteStandaloneCertificateAuthorityError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteStandaloneCertificateAuthorityRequest` | `src/Aembit/Requests/StandaloneCertificateAuthority/DeleteStandaloneCertificateAuthorityRequest.cs` |
| `DeleteStandaloneCertificateAuthorityError` | `src/Aembit/Errors/DeleteStandaloneCertificateAuthorityError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetStandaloneCertificateAuthorities

- **Signature**: `GetStandaloneCertificateAuthorities(GetStandaloneCertificateAuthoritiesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per-page` ← `PerPage`, `filter` ← `Filter`, `order` ← `Order`, `group-by` ← `GroupBy`
- **Returns**: `StandaloneCertificateResponseDtoListDto`
- **Error**: `ApiException<GetStandaloneCertificateAuthoritiesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStandaloneCertificateAuthoritiesRequest` | `src/Aembit/Requests/StandaloneCertificateAuthority/GetStandaloneCertificateAuthoritiesRequest.cs` |
| `StandaloneCertificateResponseDtoListDto` | `src/Aembit/Models/StandaloneCertificateResponseDtoListDto.cs` |
| `GetStandaloneCertificateAuthoritiesError` | `src/Aembit/Errors/GetStandaloneCertificateAuthoritiesError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetStandaloneCertificateAuthority

- **Signature**: `GetStandaloneCertificateAuthority(GetStandaloneCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `StandaloneCertificateResponseDto`
- **Error**: `ApiException<GetStandaloneCertificateAuthorityError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetStandaloneCertificateAuthorityRequest` | `src/Aembit/Requests/StandaloneCertificateAuthority/GetStandaloneCertificateAuthorityRequest.cs` |
| `StandaloneCertificateResponseDto` | `src/Aembit/Models/StandaloneCertificateResponseDto.cs` |
| `GetStandaloneCertificateAuthorityError` | `src/Aembit/Errors/GetStandaloneCertificateAuthorityError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PatchStandaloneCertificateAuthority

- **Signature**: `PatchStandaloneCertificateAuthority(PatchStandaloneCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `StandaloneCertificateResponseDto`
- **Error**: `ApiException<PatchStandaloneCertificateAuthorityError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchStandaloneCertificateAuthorityRequest` | `src/Aembit/Requests/StandaloneCertificateAuthority/PatchStandaloneCertificateAuthorityRequest.cs` |
| `StandaloneCertificatePatchDto` | `src/Aembit/Models/StandaloneCertificatePatchDto.cs` |
| `StandaloneCertificateResponseDto` | `src/Aembit/Models/StandaloneCertificateResponseDto.cs` |
| `PatchStandaloneCertificateAuthorityError` | `src/Aembit/Errors/PatchStandaloneCertificateAuthorityError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PostStandaloneCertificateAuthority

- **Signature**: `PostStandaloneCertificateAuthority(PostStandaloneCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StandaloneCertificateResponseDto`
- **Error**: `ApiException<PostStandaloneCertificateAuthorityError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostStandaloneCertificateAuthorityRequest` | `src/Aembit/Requests/StandaloneCertificateAuthority/PostStandaloneCertificateAuthorityRequest.cs` |
| `StandaloneCertificateRequestDto` | `src/Aembit/Models/StandaloneCertificateRequestDto.cs` |
| `StandaloneCertificateResponseDto` | `src/Aembit/Models/StandaloneCertificateResponseDto.cs` |
| `PostStandaloneCertificateAuthorityError` | `src/Aembit/Errors/PostStandaloneCertificateAuthorityError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PutStandaloneCertificateAuthority

- **Signature**: `PutStandaloneCertificateAuthority(PutStandaloneCertificateAuthorityRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `StandaloneCertificateResponseDto`
- **Error**: `ApiException<PutStandaloneCertificateAuthorityError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutStandaloneCertificateAuthorityRequest` | `src/Aembit/Requests/StandaloneCertificateAuthority/PutStandaloneCertificateAuthorityRequest.cs` |
| `StandaloneCertificateRequestDto` | `src/Aembit/Models/StandaloneCertificateRequestDto.cs` |
| `StandaloneCertificateResponseDto` | `src/Aembit/Models/StandaloneCertificateResponseDto.cs` |
| `PutStandaloneCertificateAuthorityError` | `src/Aembit/Errors/PutStandaloneCertificateAuthorityError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

