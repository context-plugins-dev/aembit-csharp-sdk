<!-- Generated file — do not edit; regenerated with the SDK. -->

# Credentials — operations

Accessor: `client.Credentials` · Source: `src/Aembit/Api/Credentials.cs` · 1 operation

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### EdgeApiGetCredentials

- **Auth**: `options.EdgeApiAuth`
- **Signature**: `EdgeApiGetCredentials(EdgeApiGetCredentialsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `CredentialsResponse`
- **Error**: `ApiException<EdgeApiGetCredentialsError>` — **Case A (typed)**
- **Error accessors**: `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [400, 401, 403, 429, 500] · `TryGetCredentialsResponse([NotNullWhen(true)] out CredentialsResponse? value)` [404] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `EdgeApiGetCredentialsRequest` | `src/Aembit/Requests/Credentials/EdgeApiGetCredentialsRequest.cs` |
| `CredentialsRequest` | `src/Aembit/Models/CredentialsRequest.cs` |
| `CredentialsResponse` | `src/Aembit/Models/CredentialsResponse.cs` |
| `EdgeApiGetCredentialsError` | `src/Aembit/Errors/EdgeApiGetCredentialsError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

