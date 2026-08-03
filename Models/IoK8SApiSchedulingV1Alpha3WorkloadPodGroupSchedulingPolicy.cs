using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// WorkloadPodGroupSchedulingPolicy defines the scheduling policy for a group of pods managed by a workload controller. Exactly one policy must be set.
/// </summary>
public record IoK8SApiSchedulingV1Alpha3WorkloadPodGroupSchedulingPolicy
{
    /// <summary>
    /// WorkloadPodGroupBasicSchedulingPolicy indicates standard Kubernetes scheduling behavior.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("basic")]
    public object? Basic { get; init; }

    /// <summary>
    /// WorkloadPodGroupGangSchedulingPolicy defines the parameters for gang (all-or-nothing) scheduling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gang")]
    public IoK8SApiSchedulingV1Alpha3WorkloadPodGroupGangSchedulingPolicy? Gang { get; init; }
}
