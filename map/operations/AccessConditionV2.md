<!-- Generated file — do not edit; regenerated with the SDK. -->

# AccessConditionV2 — operations

Accessor: `client.AccessConditionV2` · Source: `src/Aembit/Api/AccessConditionV2.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteAccessCondition2

- **Signature**: `DeleteAccessCondition2(DeleteAccessCondition2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteAccessCondition2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAccessCondition2Request` | `src/Aembit/Requests/AccessConditionV2/DeleteAccessCondition2Request.cs` |
| `DeleteAccessCondition2Error` | `src/Aembit/Errors/DeleteAccessCondition2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetAccessCondition2

- **Signature**: `GetAccessCondition2(GetAccessCondition2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiV2AccessConditionsResponse`
- **Error**: `ApiException<GetAccessCondition2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccessCondition2Request` | `src/Aembit/Requests/AccessConditionV2/GetAccessCondition2Request.cs` |
| `ApiV2AccessConditionsResponse` | `src/Aembit/Models/AnyOf/ApiV2AccessConditionsResponse.cs` |
| `GetAccessCondition2Error` | `src/Aembit/Errors/GetAccessCondition2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetAccessConditions2

- **Signature**: `GetAccessConditions2(GetAccessConditions2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per-page` ← `PerPage`, `filter` ← `Filter`, `order` ← `Order`, `group-by` ← `GroupBy`
- **Returns**: `AccessConditionV2DtoAccessConditionListDto`
- **Error**: `ApiException<GetAccessConditions2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccessConditions2Request` | `src/Aembit/Requests/AccessConditionV2/GetAccessConditions2Request.cs` |
| `AccessConditionV2DtoAccessConditionListDto` | `src/Aembit/Models/AccessConditionV2DtoAccessConditionListDto.cs` |
| `GetAccessConditions2Error` | `src/Aembit/Errors/GetAccessConditions2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PatchAccessCondition2

- **Signature**: `PatchAccessCondition2(PatchAccessCondition2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `ApiV2AccessConditionsResponse`
- **Error**: `ApiException<PatchAccessCondition2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchAccessCondition2Request` | `src/Aembit/Requests/AccessConditionV2/PatchAccessCondition2Request.cs` |
| `AccessConditionPatchDto` | `src/Aembit/Models/AccessConditionPatchDto.cs` |
| `ApiV2AccessConditionsResponse` | `src/Aembit/Models/AnyOf/ApiV2AccessConditionsResponse.cs` |
| `PatchAccessCondition2Error` | `src/Aembit/Errors/PatchAccessCondition2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PostAccessCondition2

- **Signature**: `PostAccessCondition2(PostAccessCondition2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiV2AccessConditionsResponse`
- **Error**: `ApiException<PostAccessCondition2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostAccessCondition2Request` | `src/Aembit/Requests/AccessConditionV2/PostAccessCondition2Request.cs` |
| `ApiV2AccessConditionsRequest` | `src/Aembit/Models/AnyOf/ApiV2AccessConditionsRequest.cs` |
| `ApiV2AccessConditionsResponse` | `src/Aembit/Models/AnyOf/ApiV2AccessConditionsResponse.cs` |
| `PostAccessCondition2Error` | `src/Aembit/Errors/PostAccessCondition2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PutAccessCondition2

- **Signature**: `PutAccessCondition2(PutAccessCondition2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `ApiV2AccessConditionsResponse`
- **Error**: `ApiException<PutAccessCondition2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutAccessCondition2Request` | `src/Aembit/Requests/AccessConditionV2/PutAccessCondition2Request.cs` |
| `ApiV2AccessConditionsRequest` | `src/Aembit/Models/AnyOf/ApiV2AccessConditionsRequest.cs` |
| `ApiV2AccessConditionsResponse` | `src/Aembit/Models/AnyOf/ApiV2AccessConditionsResponse.cs` |
| `PutAccessCondition2Error` | `src/Aembit/Errors/PutAccessCondition2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

