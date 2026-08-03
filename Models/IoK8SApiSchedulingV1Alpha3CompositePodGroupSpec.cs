using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// CompositePodGroupSpec defines the desired state of CompositePodGroup.
/// </summary>
public record IoK8SApiSchedulingV1Alpha3CompositePodGroupSpec
{
    /// <summary>
    /// CompositeDisruptionMode defines how individual entities within a composite pod group can be disrupted. Exactly one mode must be set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disruptionMode")]
    public IoK8SApiSchedulingV1Alpha3CompositeDisruptionMode? DisruptionMode { get; init; }

    /// <summary>
    /// parentCompositePodGroupName contains the name of the parent composite pod group within the same namespace as this composite pod group. It must be a DNS name. If it's nil, then this composite pod group is a root of a workload's hierarchy. This field is immutable.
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
    /// priority is the value of priority of this composite pod group. Various system components use this field to find the priority of the composite pod group. When Priority Admission Controller is enabled, it prevents users from setting this field. The admission controller populates this field from PriorityClassName. The higher the value, the higher the priority. This field is immutable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priority")]
    public int? Priority { get; init; }

    /// <summary>
    /// priorityClassName defines the priority that should be considered when scheduling this CompositePodGroup. Controllers are expected to fill this field by copying it from a CompositePodGroupTemplate. If left unspecified, it is validated and resolved similarly to the PriorityClassName field in Pods (i.e. if no priority class is specified, admission control can set this to the global default priority class if it exists. Otherwise, the composite pod group's priority will be zero). This field is immutable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priorityClassName")]
    public string? PriorityClassName { get; init; }

    /// <summary>
    /// CompositePodGroupSchedulingConstraints defines scheduling constraints (e.g. topology) for a CompositePodGroup.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedulingConstraints")]
    public IoK8SApiSchedulingV1Alpha3CompositePodGroupSchedulingConstraints? SchedulingConstraints { get; init; }

    /// <summary>
    /// CompositePodGroupSchedulingPolicy defines the scheduling configuration for a CompositePodGroup. Exactly one policy must be set.
    /// </summary>
    [JsonPropertyName("schedulingPolicy")]
    public required IoK8SApiSchedulingV1Alpha3CompositePodGroupSchedulingPolicy SchedulingPolicy { get; init; }

    /// <summary>
    /// WorkloadReference references the Workload object together with the template that was used to create a particular PodGroup.
    /// </summary>
    [JsonPropertyName("workloadRef")]
    public required IoK8SApiSchedulingV1Alpha3WorkloadReference WorkloadRef { get; init; }
}
