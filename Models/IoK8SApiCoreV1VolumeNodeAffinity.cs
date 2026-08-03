using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// VolumeNodeAffinity defines constraints that limit what nodes this volume can be accessed from.
/// </summary>
public record IoK8SApiCoreV1VolumeNodeAffinity
{
    /// <summary>
    /// A node selector represents the union of the results of one or more label queries over a set of nodes; that is, it represents the OR of the selectors represented by the node selector terms.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("required")]
    public IoK8SApiCoreV1NodeSelector? Required { get; init; }
}
