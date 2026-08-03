using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// WorkloadPodGroupDisruptionMode defines how individual pods within a group can be disrupted. Exactly one mode must be set.
/// </summary>
public record IoK8SApiSchedulingV1Alpha3WorkloadPodGroupDisruptionMode
{
    /// <summary>
    /// WorkloadPodGroupAllDisruptionMode indicates that all pods in the group must be disrupted together.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("all")]
    public object? All { get; init; }

    /// <summary>
    /// WorkloadPodGroupSingleDisruptionMode indicates that individual pods can be disrupted independently.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("single")]
    public object? Single { get; init; }
}
