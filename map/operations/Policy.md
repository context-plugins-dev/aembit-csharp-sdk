<!-- Generated file — do not edit; regenerated with the SDK. -->

# Policy — operations

Accessor: `client.Policy` · Source: `src/Aembit/Api/Policy.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetComplianceSettings2

- **Signature**: `GetComplianceSettings2(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<SettingDto>`
- **Error**: `ApiException<GetComplianceSettings2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SettingDto` | `src/Aembit/Models/SettingDto.cs` |
| `GetComplianceSettings2Error` | `src/Aembit/Errors/GetComplianceSettings2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### UpdateComplianceSetting2

- **Signature**: `UpdateComplianceSetting2(UpdateComplianceSetting2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SettingDto`
- **Error**: `ApiException<UpdateComplianceSetting2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateComplianceSetting2Request` | `src/Aembit/Requests/Policy/UpdateComplianceSetting2Request.cs` |
| `SettingDto` | `src/Aembit/Models/SettingDto.cs` |
| `UpdateComplianceSetting2Error` | `src/Aembit/Errors/UpdateComplianceSetting2Error.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

