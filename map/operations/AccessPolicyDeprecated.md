<!-- Generated file — do not edit; regenerated with the SDK. -->

# AccessPolicyDeprecated — operations

Accessor: `client.AccessPolicyDeprecated` · Source: `src/Aembit/Api/AccessPolicyDeprecated.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteAccessPolicy

- **Signature**: `DeleteAccessPolicy(DeleteAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteAccessPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAccessPolicyRequest` | `src/Aembit/Requests/AccessPolicyDeprecated/DeleteAccessPolicyRequest.cs` |
| `DeleteAccessPolicyError` | `src/Aembit/Errors/DeleteAccessPolicyError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetAccessPolicies

- **Signature**: `GetAccessPolicies(GetAccessPoliciesRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per-page` ← `PerPage`, `filter` ← `Filter`, `order` ← `Order`, `group-by` ← `GroupBy`
- **Returns**: `PolicyListDto`
- **Error**: `ApiException<GetAccessPoliciesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccessPoliciesRequest` | `src/Aembit/Requests/AccessPolicyDeprecated/GetAccessPoliciesRequest.cs` |
| `PolicyListDto` | `src/Aembit/Models/PolicyListDto.cs` |
| `GetAccessPoliciesError` | `src/Aembit/Errors/GetAccessPoliciesError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetAccessPolicy

- **Signature**: `GetAccessPolicy(GetAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `PolicyExternalDto`
- **Error**: `ApiException<GetAccessPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccessPolicyRequest` | `src/Aembit/Requests/AccessPolicyDeprecated/GetAccessPolicyRequest.cs` |
| `PolicyExternalDto` | `src/Aembit/Models/PolicyExternalDto.cs` |
| `GetAccessPolicyError` | `src/Aembit/Errors/GetAccessPolicyError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetAccessPolicyByWorkloads

- **Signature**: `GetAccessPolicyByWorkloads(GetAccessPolicyByWorkloadsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `ClientWorkloadId`, `ServerWorkloadId`
- **Returns**: `PolicyExternalDto`
- **Error**: `ApiException<GetAccessPolicyByWorkloadsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccessPolicyByWorkloadsRequest` | `src/Aembit/Requests/AccessPolicyDeprecated/GetAccessPolicyByWorkloadsRequest.cs` |
| `PolicyExternalDto` | `src/Aembit/Models/PolicyExternalDto.cs` |
| `GetAccessPolicyByWorkloadsError` | `src/Aembit/Errors/GetAccessPolicyByWorkloadsError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PatchAccessPolicy

- **Signature**: `PatchAccessPolicy(PatchAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `PolicyDto`
- **Error**: `ApiException<PatchAccessPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchAccessPolicyRequest` | `src/Aembit/Requests/AccessPolicyDeprecated/PatchAccessPolicyRequest.cs` |
| `PolicyPatchDto` | `src/Aembit/Models/PolicyPatchDto.cs` |
| `PolicyDto` | `src/Aembit/Models/PolicyDto.cs` |
| `PatchAccessPolicyError` | `src/Aembit/Errors/PatchAccessPolicyError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PostAccessPolicy

- **Signature**: `PostAccessPolicy(PostAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `PolicyDto`
- **Error**: `ApiException<PostAccessPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostAccessPolicyRequest` | `src/Aembit/Requests/AccessPolicyDeprecated/PostAccessPolicyRequest.cs` |
| `PolicyDto` | `src/Aembit/Models/PolicyDto.cs` |
| `PostAccessPolicyError` | `src/Aembit/Errors/PostAccessPolicyError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PostAccessPolicyNote

- **Signature**: `PostAccessPolicyNote(PostAccessPolicyNoteRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<PostAccessPolicyNoteError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostAccessPolicyNoteRequest` | `src/Aembit/Requests/AccessPolicyDeprecated/PostAccessPolicyNoteRequest.cs` |
| `PolicyNoteDto` | `src/Aembit/Models/PolicyNoteDto.cs` |
| `PostAccessPolicyNoteError` | `src/Aembit/Errors/PostAccessPolicyNoteError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PutAccessPolicy

- **Signature**: `PutAccessPolicy(PutAccessPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `PolicyDto`
- **Error**: `ApiException<PutAccessPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutAccessPolicyRequest` | `src/Aembit/Requests/AccessPolicyDeprecated/PutAccessPolicyRequest.cs` |
| `PolicyDto` | `src/Aembit/Models/PolicyDto.cs` |
| `PutAccessPolicyError` | `src/Aembit/Errors/PutAccessPolicyError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

