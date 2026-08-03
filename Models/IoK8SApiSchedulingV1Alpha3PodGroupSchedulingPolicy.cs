using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PodGroupSchedulingPolicy defines the scheduling configuration for a PodGroup. Exactly one policy must be set. The policy is chosen at creation time by setting either the Basic or Gang field. The PodGroup may not change policy after creation. Fields within chosen policy may be updated after creation when their individual fields allow it.
/// </summary>
public record IoK8SApiSchedulingV1Alpha3PodGroupSchedulingPolicy
{
    /// <summary>
    /// BasicSchedulingPolicy indicates that standard Kubernetes scheduling behavior should be used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("basic")]
    public object? Basic { get; init; }

    /// <summary>
    /// GangSchedulingPolicy defines the parameters for gang scheduling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gang")]
    public IoK8SApiSchedulingV1Alpha3GangSchedulingPolicy? Gang { get; init; }
}
