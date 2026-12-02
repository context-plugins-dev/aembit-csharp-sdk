using Aembit.Models;

namespace Aembit.Requests.Policy;

/// <summary>
/// The inputs of the UpdateComplianceSetting2 operation.
/// </summary>
public sealed record UpdateComplianceSetting2Request
{
    /// <summary>
    /// SettingDTO
    /// </summary>
    public SettingDto? Body { get; init; }
}
