using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// WorkloadPodGroupGangSchedulingPolicy defines the parameters for gang (all-or-nothing) scheduling.
/// </summary>
public record IoK8SApiSchedulingV1Alpha3WorkloadPodGroupGangSchedulingPolicy
{
    /// <summary>
    /// minCount is the minimum number of pods that must be scheduled at the same time for the scheduler to admit the entire group. This field is optional. If it is not specified, the controller should inject a context-specific sane default (e.g., parallelism for a Job). If set, it must be a positive integer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minCount")]
    public int? MinCount { get; init; }
}
