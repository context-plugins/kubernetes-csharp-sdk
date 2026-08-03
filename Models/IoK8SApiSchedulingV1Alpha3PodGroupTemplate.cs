using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PodGroupTemplate represents a template for a set of pods with a scheduling policy.
/// </summary>
public record IoK8SApiSchedulingV1Alpha3PodGroupTemplate
{
    /// <summary>
    /// DisruptionMode defines how individual entities within a group can be disrupted. Exactly one mode can be set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disruptionMode")]
    public IoK8SApiSchedulingV1Alpha3DisruptionMode? DisruptionMode { get; init; }

    /// <summary>
    /// name is a unique identifier for the PodGroupTemplate within the Workload. It must be a DNS label. This field is immutable.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// preemptionPolicy is the Policy for preempting pods/podgroups with lower priority. One of Never, PreemptLowerPriority. This field is immutable. This field is available only when the PodGroupPreemptionPolicy feature gate is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preemptionPolicy")]
    public string? PreemptionPolicy { get; init; }

    /// <summary>
    /// priority is the value of priority of pod groups created from this template. Various system components use this field to find the priority of the pod group. The higher the value, the higher the priority. This field is immutable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priority")]
    public int? Priority { get; init; }

    /// <summary>
    /// priorityClassName indicates the priority that should be considered when scheduling a pod group created from this template. This field is immutable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priorityClassName")]
    public string? PriorityClassName { get; init; }

    /// <summary>
    /// resourceClaims defines which ResourceClaims may be shared among Pods in the group. Pods consume the devices allocated to a PodGroup's claim by defining a claim in its own Spec.ResourceClaims that matches the PodGroup's claim exactly. The claim must have the same name and refer to the same ResourceClaim or ResourceClaimTemplate.
    /// <para>
    /// This is a beta-level field and requires that the DRAWorkloadResourceClaims feature gate is enabled.
    /// </para>
    /// <para>
    /// This field is immutable.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceClaims")]
    public IReadOnlyList<IoK8SApiSchedulingV1Alpha3PodGroupResourceClaim>? ResourceClaims { get; init; }

    /// <summary>
    /// PodGroupSchedulingConstraints defines scheduling constraints (e.g. topology) for a PodGroup.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedulingConstraints")]
    public IoK8SApiSchedulingV1Alpha3PodGroupSchedulingConstraints? SchedulingConstraints { get; init; }

    /// <summary>
    /// PodGroupSchedulingPolicy defines the scheduling configuration for a PodGroup. Exactly one policy must be set. The policy is chosen at creation time by setting either the Basic or Gang field. The PodGroup may not change policy after creation. Fields within chosen policy may be updated after creation when their individual fields allow it.
    /// </summary>
    [JsonPropertyName("schedulingPolicy")]
    public required IoK8SApiSchedulingV1Alpha3PodGroupSchedulingPolicy SchedulingPolicy { get; init; }
}
