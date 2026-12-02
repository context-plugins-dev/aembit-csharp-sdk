<!-- Generated file — do not edit; regenerated with the SDK. -->

# Auth — operations

Accessor: `client.Auth` · Source: `src/Aembit/Api/Auth.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### EdgeApiAuth

- **Signature**: `EdgeApiAuth(EdgeApiAuthRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `TokenDto`
- **Error**: `ApiException<EdgeApiAuthError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [400, 401, 429, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EdgeApiAuthRequest` | `src/Aembit/Requests/Auth/EdgeApiAuthRequest.cs` |
| `AuthRequest` | `src/Aembit/Models/AuthRequest.cs` |
| `TokenDto` | `src/Aembit/Models/TokenDto.cs` |
| `EdgeApiAuthError` | `src/Aembit/Errors/EdgeApiAuthError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

