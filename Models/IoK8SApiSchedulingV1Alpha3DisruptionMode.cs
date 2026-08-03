using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// DisruptionMode defines how individual entities within a group can be disrupted. Exactly one mode can be set.
/// </summary>
public record IoK8SApiSchedulingV1Alpha3DisruptionMode
{
    /// <summary>
    /// AllDisruptionMode specifies that children can only be disrupted together.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("all")]
    public object? All { get; init; }

    /// <summary>
    /// SingleDisruptionMode specifies that children can be disrupted independently.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("single")]
    public object? Single { get; init; }
}
