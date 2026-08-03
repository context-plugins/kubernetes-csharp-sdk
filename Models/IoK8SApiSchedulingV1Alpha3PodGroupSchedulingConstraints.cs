using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PodGroupSchedulingConstraints defines scheduling constraints (e.g. topology) for a PodGroup.
/// </summary>
public record IoK8SApiSchedulingV1Alpha3PodGroupSchedulingConstraints
{
    /// <summary>
    /// topology defines the topology constraints for the pod group. Currently only a single topology constraint can be specified. This may change in the future.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("topology")]
    public IReadOnlyList<IoK8SApiSchedulingV1Alpha3TopologyConstraint>? Topology { get; init; }
}
