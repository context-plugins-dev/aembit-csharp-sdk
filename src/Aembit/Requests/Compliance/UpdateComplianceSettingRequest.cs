using Aembit.Models;

namespace Aembit.Requests.Compliance;

/// <summary>
/// The inputs of the UpdateComplianceSetting operation.
/// </summary>
public sealed record UpdateComplianceSettingRequest
{
    /// <summary>
    /// SettingDTO
    /// </summary>
    public SettingDto? Body { get; init; }
}
