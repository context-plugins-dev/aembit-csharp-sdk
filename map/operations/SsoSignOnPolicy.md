<!-- Generated file — do not edit; regenerated with the SDK. -->

# SsoSignOnPolicy — operations

Accessor: `client.SsoSignOnPolicy` · Source: `src/Aembit/Api/SsoSignOnPolicy.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### PutSsoSignonPolicy

- **Signature**: `PutSsoSignonPolicy(PutSsoSignonPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SsoSignInPolicyDto`
- **Error**: `ApiException<PutSsoSignonPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutSsoSignonPolicyRequest` | `src/Aembit/Requests/SsoSignOnPolicy/PutSsoSignonPolicyRequest.cs` |
| `SsoSignInPolicyDto` | `src/Aembit/Models/SsoSignInPolicyDto.cs` |
| `PutSsoSignonPolicyError` | `src/Aembit/Errors/PutSsoSignonPolicyError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

