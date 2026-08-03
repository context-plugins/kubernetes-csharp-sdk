using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PodGroupStatus represents information about the status of a pod group.
/// </summary>
public record IoK8SApiSchedulingV1Alpha3PodGroupStatus
{
    /// <summary>
    /// conditions represent the latest observations of the PodGroup's state.
    /// <para>
    /// Known condition types: - "PodGroupInitiallyScheduled": Indicates whether the scheduling requirement has been satisfied. Once this condition transitions to True, it serves as a terminal state and will never revert to False, even if pods are subsequently evicted and group constraints are no longer met. - "DisruptionTarget": Indicates whether the PodGroup is about to be terminated
    ///   due to disruption such as preemption.
    /// </para>
    /// <para>
    /// Known reasons for the PodGroupInitiallyScheduled condition: - "Unschedulable": The PodGroup cannot be scheduled due to resource constraints,
    ///   affinity/anti-affinity rules, or insufficient capacity for the gang.
    /// - "SchedulerError": The PodGroup cannot be scheduled due to some internal error
    ///   that happened during scheduling, for example due to nodeAffinity parsing errors.
    /// </para>
    /// <para>
    /// Known reasons for the DisruptionTarget condition: - "PreemptionByScheduler": The PodGroup was preempted by the scheduler to make room for
    ///   higher-priority PodGroups or Pods.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditions")]
    public IReadOnlyList<IoK8SApimachineryPkgApisMetaV1Condition>? Conditions { get; init; }

    /// <summary>
    /// resourceClaimStatuses is status of resource claims.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceClaimStatuses")]
    public IReadOnlyList<IoK8SApiSchedulingV1Alpha3PodGroupResourceClaimStatus>? ResourceClaimStatuses { get; init; }
}
