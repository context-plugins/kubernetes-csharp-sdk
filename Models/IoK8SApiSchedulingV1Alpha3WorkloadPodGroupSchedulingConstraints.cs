using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// WorkloadPodGroupSchedulingConstraints defines leaf-level scheduling constraints, such as topology.
/// </summary>
public record IoK8SApiSchedulingV1Alpha3WorkloadPodGroupSchedulingConstraints
{
    /// <summary>
    /// topology specifies desired topological placements for all pods within the pod group. If unset, no topology placement is requested.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("topology")]
    public IReadOnlyList<IoK8SApiSchedulingV1Alpha3TopologyConstraint>? Topology { get; init; }
}
