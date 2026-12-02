<!-- Generated file — do not edit; regenerated with the SDK. -->

# AccessConditionApi — operations

Accessor: `client.AccessConditionApi` · Source: `src/Aembit/Api/AccessConditionApi.cs` · 6 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteAccessCondition

- **Signature**: `DeleteAccessCondition(DeleteAccessConditionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteAccessConditionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401, 404] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAccessConditionRequest` | `src/Aembit/Requests/AccessConditionApi/DeleteAccessConditionRequest.cs` |
| `DeleteAccessConditionError` | `src/Aembit/Errors/DeleteAccessConditionError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetAccessCondition

- **Signature**: `GetAccessCondition(GetAccessConditionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AccessConditionDto`
- **Error**: `ApiException<GetAccessConditionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccessConditionRequest` | `src/Aembit/Requests/AccessConditionApi/GetAccessConditionRequest.cs` |
| `AccessConditionDto` | `src/Aembit/Models/AccessConditionDto.cs` |
| `GetAccessConditionError` | `src/Aembit/Errors/GetAccessConditionError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetAccessConditions

- **Signature**: `GetAccessConditions(GetAccessConditionsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per-page` ← `PerPage`, `filter` ← `Filter`, `order` ← `Order`, `group-by` ← `GroupBy`
- **Returns**: `AccessConditionDtoAccessConditionListDto`
- **Error**: `ApiException<GetAccessConditionsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAccessConditionsRequest` | `src/Aembit/Requests/AccessConditionApi/GetAccessConditionsRequest.cs` |
| `AccessConditionDtoAccessConditionListDto` | `src/Aembit/Models/AccessConditionDtoAccessConditionListDto.cs` |
| `GetAccessConditionsError` | `src/Aembit/Errors/GetAccessConditionsError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PatchAccessCondition

- **Signature**: `PatchAccessCondition(PatchAccessConditionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AccessConditionDto`
- **Error**: `ApiException<PatchAccessConditionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchAccessConditionRequest` | `src/Aembit/Requests/AccessConditionApi/PatchAccessConditionRequest.cs` |
| `AccessConditionPatchDto` | `src/Aembit/Models/AccessConditionPatchDto.cs` |
| `AccessConditionDto` | `src/Aembit/Models/AccessConditionDto.cs` |
| `PatchAccessConditionError` | `src/Aembit/Errors/PatchAccessConditionError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PostAccessCondition

- **Signature**: `PostAccessCondition(PostAccessConditionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AccessConditionDto`
- **Error**: `ApiException<PostAccessConditionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostAccessConditionRequest` | `src/Aembit/Requests/AccessConditionApi/PostAccessConditionRequest.cs` |
| `AccessConditionDto` | `src/Aembit/Models/AccessConditionDto.cs` |
| `PostAccessConditionError` | `src/Aembit/Errors/PostAccessConditionError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PutAccessCondition

- **Signature**: `PutAccessCondition(PutAccessConditionRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AccessConditionDto`
- **Error**: `ApiException<PutAccessConditionError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutAccessConditionRequest` | `src/Aembit/Requests/AccessConditionApi/PutAccessConditionRequest.cs` |
| `AccessConditionDto` | `src/Aembit/Models/AccessConditionDto.cs` |
| `PutAccessConditionError` | `src/Aembit/Errors/PutAccessConditionError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

