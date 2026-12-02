using System.Text.Json.Serialization;

namespace Aembit.Models;

public record WizAccessConditionDtoProperties
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serverless")]
    public bool? Serverless { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerClusterConnected")]
    public bool? ContainerClusterConnected { get; init; }
}
