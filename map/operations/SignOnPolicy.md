<!-- Generated file — do not edit; regenerated with the SDK. -->

# SignOnPolicy — operations

Accessor: `client.SignOnPolicy` · Source: `src/Aembit/Api/SignOnPolicy.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetSignonPolicy

- **Signature**: `GetSignonPolicy(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `GetSignInPolicyDto`
- **Error**: `ApiException<GetSignonPolicyError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `GetSignInPolicyDto` | `src/Aembit/Models/GetSignInPolicyDto.cs` |
| `GetSignonPolicyError` | `src/Aembit/Errors/GetSignonPolicyError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

