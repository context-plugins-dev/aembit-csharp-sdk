<!-- Generated file — do not edit; regenerated with the SDK. -->

# AgentController — operations

Accessor: `client.AgentController` · Source: `src/Aembit/Api/AgentController.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteAgentController

- **Signature**: `DeleteAgentController(DeleteAgentControllerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteAgentControllerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAgentControllerRequest` | `src/Aembit/Requests/AgentController/DeleteAgentControllerRequest.cs` |
| `DeleteAgentControllerError` | `src/Aembit/Errors/DeleteAgentControllerError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetAgentController

- **Signature**: `GetAgentController(GetAgentControllerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AgentControllerDto`
- **Error**: `ApiException<GetAgentControllerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAgentControllerRequest` | `src/Aembit/Requests/AgentController/GetAgentControllerRequest.cs` |
| `AgentControllerDto` | `src/Aembit/Models/AgentControllerDto.cs` |
| `GetAgentControllerError` | `src/Aembit/Errors/GetAgentControllerError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetAgentControllers

- **Signature**: `GetAgentControllers(GetAgentControllersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per-page` ← `PerPage`, `filter` ← `Filter`, `order` ← `Order`, `group-by` ← `GroupBy`, `check-tls-type` ← `CheckTlsType`
- **Returns**: `AgentControllerListDto`
- **Error**: `ApiException<GetAgentControllersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetAgentControllersRequest` | `src/Aembit/Requests/AgentController/GetAgentControllersRequest.cs` |
| `AgentControllerListDto` | `src/Aembit/Models/AgentControllerListDto.cs` |
| `GetAgentControllersError` | `src/Aembit/Errors/GetAgentControllersError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PatchAgentController

- **Signature**: `PatchAgentController(PatchAgentControllerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `AgentControllerDto`
- **Error**: `ApiException<PatchAgentControllerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchAgentControllerRequest` | `src/Aembit/Requests/AgentController/PatchAgentControllerRequest.cs` |
| `AgentControllerPatchDto` | `src/Aembit/Models/AgentControllerPatchDto.cs` |
| `AgentControllerDto` | `src/Aembit/Models/AgentControllerDto.cs` |
| `PatchAgentControllerError` | `src/Aembit/Errors/PatchAgentControllerError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PostAgentController

- **Signature**: `PostAgentController(PostAgentControllerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AgentControllerDto`
- **Error**: `ApiException<PostAgentControllerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostAgentControllerRequest` | `src/Aembit/Requests/AgentController/PostAgentControllerRequest.cs` |
| `AgentControllerDto` | `src/Aembit/Models/AgentControllerDto.cs` |
| `PostAgentControllerError` | `src/Aembit/Errors/PostAgentControllerError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PostAgentControllerDeviceCode

- **Signature**: `PostAgentControllerDeviceCode(PostAgentControllerDeviceCodeRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `AgentControllerExternalId`
- **Returns**: `AgentControllerDeviceCodeDto`
- **Error**: `ApiException<PostAgentControllerDeviceCodeError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostAgentControllerDeviceCodeRequest` | `src/Aembit/Requests/AgentController/PostAgentControllerDeviceCodeRequest.cs` |
| `AgentControllerDeviceCodeDto` | `src/Aembit/Models/AgentControllerDeviceCodeDto.cs` |
| `PostAgentControllerDeviceCodeError` | `src/Aembit/Errors/PostAgentControllerDeviceCodeError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PutAgentController

- **Signature**: `PutAgentController(PutAgentControllerRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `AgentControllerDto`
- **Error**: `ApiException<PutAgentControllerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutAgentControllerRequest` | `src/Aembit/Requests/AgentController/PutAgentControllerRequest.cs` |
| `AgentControllerDto` | `src/Aembit/Models/AgentControllerDto.cs` |
| `PutAgentControllerError` | `src/Aembit/Errors/PutAgentControllerError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

