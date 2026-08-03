using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// NodePodPreemptionPolicy defines the node-level policies governing preemption for pods on this node.
/// </summary>
public record IoK8SApiCoreV1NodePodPreemptionPolicy
{
    /// <summary>
    /// DisableResizePreemption lists the owners (e.g., autoscalers, operators, administrators) that have requested to disable scheduler and Kubelet preemption for in-place pod resize on this node. If this list is non-empty, resize-induced preemption is disabled on this node. This is an alpha field and requires enabling the InPlacePodVerticalScalingSchedulerPreemption feature gate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("disableResizePreemption")]
    public IReadOnlyList<string>? DisableResizePreemption { get; init; }
}
