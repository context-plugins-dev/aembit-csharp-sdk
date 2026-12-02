<!-- Generated file — do not edit; regenerated with the SDK. -->

# MfaSignOnPolicy — operations

Accessor: `client.MfaSignOnPolicy` · Source: `src/Aembit/Api/MfaSignOnPolicy.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### PutMfaSignonPolicy

- **Signature**: `PutMfaSignonPolicy(PutMfaSignonPolicyRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `MfaSignInPolicyDto`
- **Error**: `ApiException<PutMfaSignonPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `PutMfaSignonPolicyRequest` | `src/Aembit/Requests/MfaSignOnPolicy/PutMfaSignonPolicyRequest.cs` |
| `MfaSignInPolicyDto` | `src/Aembit/Models/MfaSignInPolicyDto.cs` |
| `PutMfaSignonPolicyError` | `src/Aembit/Errors/PutMfaSignonPolicyError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

