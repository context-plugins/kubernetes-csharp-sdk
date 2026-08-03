using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// JobSchedulingConfiguration composes the reusable workload-aware scheduling building blocks.
/// </summary>
public record IoK8SApiBatchV1JobSchedulingConfiguration
{
    /// <summary>
    /// WorkloadPodGroupDisruptionMode defines how individual pods within a group can be disrupted. Exactly one mode must be set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disruptionMode")]
    public IoK8SApiSchedulingV1Alpha3WorkloadPodGroupDisruptionMode? DisruptionMode { get; init; }

    /// <summary>
    /// ResourceClaims defines which ResourceClaims may be shared among Pods in the Job. Pods consume the devices allocated to a PodGroup's claim by defining a claim in its own Spec.ResourceClaims that matches the PodGroup's claim exactly. The claim must have the same name and refer to the same ResourceClaim or ResourceClaimTemplate. At most 4 claims may be set, matching the limit on the resulting PodGroup. This list is immutable after creation: entries may neither be added, removed, nor modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceClaims")]
    public IReadOnlyList<IoK8SApiSchedulingV1Alpha3WorkloadPodGroupResourceClaim>? ResourceClaims { get; init; }

    /// <summary>
    /// WorkloadPodGroupSchedulingConstraints defines leaf-level scheduling constraints, such as topology.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedulingConstraints")]
    public IoK8SApiSchedulingV1Alpha3WorkloadPodGroupSchedulingConstraints? SchedulingConstraints { get; init; }

    /// <summary>
    /// WorkloadPodGroupSchedulingPolicy defines the scheduling policy for a group of pods managed by a workload controller. Exactly one policy must be set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedulingPolicy")]
    public IoK8SApiSchedulingV1Alpha3WorkloadPodGroupSchedulingPolicy? SchedulingPolicy { get; init; }
}
