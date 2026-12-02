<!-- Generated file — do not edit; regenerated with the SDK. -->

# Compliance — operations

Accessor: `client.Compliance` · Source: `src/Aembit/Api/Compliance.cs` · 2 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### GetComplianceSettings

- **Signature**: `GetComplianceSettings(RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `IReadOnlyList<SettingDto>`
- **Error**: `ApiException<GetComplianceSettingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `SettingDto` | `src/Aembit/Models/SettingDto.cs` |
| `GetComplianceSettingsError` | `src/Aembit/Errors/GetComplianceSettingsError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

### UpdateComplianceSetting

- **Signature**: `UpdateComplianceSetting(UpdateComplianceSettingRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
- **Returns**: `SettingDto`
- **Error**: `ApiException<UpdateComplianceSettingError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 401] · `TryGetGenericResponseDto([NotNullWhen(true)] out GenericResponseDto? value)` [500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateComplianceSettingRequest` | `src/Aembit/Requests/Compliance/UpdateComplianceSettingRequest.cs` |
| `SettingDto` | `src/Aembit/Models/SettingDto.cs` |
| `UpdateComplianceSettingError` | `src/Aembit/Errors/UpdateComplianceSettingError.cs` |
| `GenericResponseDto` | `src/Aembit/Models/GenericResponseDto.cs` |

