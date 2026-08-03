using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// CompositePodGroupSchedulingConstraints defines scheduling constraints (e.g. topology) for a CompositePodGroup.
/// </summary>
public record IoK8SApiSchedulingV1Alpha3CompositePodGroupSchedulingConstraints
{
    /// <summary>
    /// topology defines the topology constraints for the composite pod group. Currently only a single topology constraint can be specified. This may change in the future.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("topology")]
    public IReadOnlyList<IoK8SApiSchedulingV1Alpha3TopologyConstraint>? Topology { get; init; }
}
