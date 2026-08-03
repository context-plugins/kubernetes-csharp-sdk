using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// CompositePodGroupStatus represents information about the status of a composite pod group.
/// </summary>
public record IoK8SApiSchedulingV1Alpha3CompositePodGroupStatus
{
    /// <summary>
    /// conditions represent the latest observations of the CompositePodGroup's state.
    /// <para>
    /// Known condition types: - "CompositePodGroupInitiallyScheduled": Indicates whether the overall scheduling requirement
    ///   for the subtree under this CompositePodGroup has been satisfied. Once this condition
    ///   transitions to True, it serves as a terminal state and will never revert to False,
    ///   even if pods are subsequently deleted and group constraints are no longer met.
    /// - "DisruptionTarget": Indicates whether the CompositePodGroup is about to be terminated
    ///   due to disruption such as preemption.
    /// </para>
    /// <para>
    /// Known reasons for the CompositePodGroupInitiallyScheduled condition: - "Unschedulable": The CompositePodGroup's subtree could not be placed due to resource constraints,
    ///   affinity/anti-affinity, or topological constraints.
    /// - "SchedulerError": The CompositePodGroup cannot be scheduled due to some internal error
    ///   that occurred during scheduling.
    /// - "Invalid": Set to True when kube-scheduler detects an invalid group layout during
    ///   runtime validation. The <c>message</c> field details the specific layout violation (such as
    ///   a detected cycle, exceeding the maximum depth of 4, or referencing multiple distinct Workloads).
    /// </para>
    /// <para>
    /// Known reasons for the DisruptionTarget condition: - "PreemptionByScheduler": The CompositePodGroup was targeted by the scheduler's preemption loop
    ///   to free up capacity for higher-priority preemptors.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditions")]
    public IReadOnlyList<IoK8SApimachineryPkgApisMetaV1Condition>? Conditions { get; init; }
}
