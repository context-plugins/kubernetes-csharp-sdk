using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PodGroupSpec defines the desired state of a PodGroup.
/// </summary>
public record IoK8SApiSchedulingV1Alpha3PodGroupSpec
{
    /// <summary>
    /// DisruptionMode defines how individual entities within a group can be disrupted. Exactly one mode can be set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disruptionMode")]
    public IoK8SApiSchedulingV1Alpha3DisruptionMode? DisruptionMode { get; init; }

    /// <summary>
    /// parentCompositePodGroupName contains the name of the parent composite pod group within the same namespace as this pod group. If it's nil, then this pod group is a root of a workload's hierarchy. This field is used only when the CompositePodGroup feature gate is enabled. This field is immutable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parentCompositePodGroupName")]
    public string? ParentCompositePodGroupName { get; init; }

    /// <summary>
    /// preemptionPolicy is the Policy for preempting pods/podgroups with lower priority. One of Never, PreemptLowerPriority. Defaults to PreemptLowerPriority if unset. When Priority Admission Controller is enabled, it populates this field from PriorityClassName, and defaults to PreemptLowerPriority if value is unset in PriorityClass. This field is immutable. This field is available only when the PodGroupPreemptionPolicy feature gate is enabled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preemptionPolicy")]
    public string? PreemptionPolicy { get; init; }

    /// <summary>
    /// priority is the value of priority of this pod group. Various system components use this field to find the priority of the pod group. When Priority Admission Controller is enabled, it prevents users from setting this field. The admission controller populates this field from PriorityClassName. The higher the value, the higher the priority. This field is immutable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priority")]
    public int? Priority { get; init; }

    /// <summary>
    /// priorityClassName defines the priority that should be considered when scheduling this pod group. Controllers are expected to fill this field by copying it from a PodGroupTemplate. Otherwise, it is validated and resolved similarly to the PriorityClassName on PodGroupTemplate (i.e. if no priority class is specified, admission control can set this to the global default priority class if it exists. Otherwise, the pod group's priority will be zero). This field is immutable.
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

    /// <summary>
    /// WorkloadReference references the Workload object together with the template that was used to create a particular PodGroup.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("workloadRef")]
    public IoK8SApiSchedulingV1Alpha3WorkloadReference? WorkloadRef { get; init; }
}
