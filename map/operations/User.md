<!-- Generated file — do not edit; regenerated with the SDK. -->

# User — operations

Accessor: `client.User` · Source: `src/Aembit/Api/User.cs` · 7 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### DeleteUser

- **Signature**: `DeleteUser(DeleteUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteUserRequest` | `src/Aembit/Requests/User/DeleteUserRequest.cs` |
| `DeleteUserError` | `src/Aembit/Errors/DeleteUserError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetUser

- **Signature**: `GetUser(GetUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `UserDto`
- **Error**: `ApiException<GetUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetUserRequest` | `src/Aembit/Requests/User/GetUserRequest.cs` |
| `UserDto` | `src/Aembit/Models/UserDto.cs` |
| `GetUserError` | `src/Aembit/Errors/GetUserError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### GetUsers

- **Signature**: `GetUsers(GetUsersRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Query params (wire ← C#)**: `page` ← `Page`, `per-page` ← `PerPage`, `filter` ← `Filter`, `order` ← `Order`, `group-by` ← `GroupBy`
- **Returns**: `UserListDto`
- **Error**: `ApiException<GetUsersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetUsersRequest` | `src/Aembit/Requests/User/GetUsersRequest.cs` |
| `UserListDto` | `src/Aembit/Models/UserListDto.cs` |
| `GetUsersError` | `src/Aembit/Errors/GetUsersError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PatchUser

- **Signature**: `PatchUser(PatchUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `UserDto`
- **Error**: `ApiException<PatchUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PatchUserRequest` | `src/Aembit/Requests/User/PatchUserRequest.cs` |
| `UserPatchDto` | `src/Aembit/Models/UserPatchDto.cs` |
| `UserDto` | `src/Aembit/Models/UserDto.cs` |
| `PatchUserError` | `src/Aembit/Errors/PatchUserError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PostUser

- **Signature**: `PostUser(PostUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `UserDto`
- **Error**: `ApiException<PostUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostUserRequest` | `src/Aembit/Requests/User/PostUserRequest.cs` |
| `UserDto` | `src/Aembit/Models/UserDto.cs` |
| `PostUserError` | `src/Aembit/Errors/PostUserError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### PostUserUnlock

- **Signature**: `PostUserUnlock(PostUserUnlockRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `GenericResponseDto`
- **Error**: `ApiException<PostUserUnlockError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PostUserUnlockRequest` | `src/Aembit/Requests/User/PostUserUnlockRequest.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |
| `PostUserUnlockError` | `src/Aembit/Errors/PostUserUnlockError.cs` |

### PutUser

- **Signature**: `PutUser(PutUserRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `Id`
- **Returns**: `UserDto`
- **Error**: `ApiException<PutUserError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutUserRequest` | `src/Aembit/Requests/User/PutUserRequest.cs` |
| `UserDto` | `src/Aembit/Models/UserDto.cs` |
| `PutUserError` | `src/Aembit/Errors/PutUserError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

