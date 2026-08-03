using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// The weights of all of the matched WeightedPodAffinityTerm fields are added per-node to find the most preferred node(s)
/// </summary>
public record IoK8SApiCoreV1WeightedPodAffinityTerm
{
    /// <summary>
    /// Defines a set of pods (namely those matching the labelSelector relative to the given namespace(s)) that this pod should be co-located (affinity) or not co-located (anti-affinity) with, where co-located is defined as running on a node whose value of the label with key &lt;topologyKey&gt; matches that of any node on which a pod of the set of pods is running
    /// </summary>
    [JsonPropertyName("podAffinityTerm")]
    public required IoK8SApiCoreV1PodAffinityTerm PodAffinityTerm { get; init; }

    /// <summary>
    /// weight associated with matching the corresponding podAffinityTerm, in the range 1-100.
    /// </summary>
    [JsonPropertyName("weight")]
    public required int Weight { get; init; }
}
