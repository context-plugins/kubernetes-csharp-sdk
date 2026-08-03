using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// An empty preferred scheduling term matches all objects with implicit weight 0 (i.e. it's a no-op). A null preferred scheduling term matches no objects (i.e. is also a no-op).
/// </summary>
public record IoK8SApiCoreV1PreferredSchedulingTerm
{
    /// <summary>
    /// A null or empty node selector term matches no objects. The requirements of them are ANDed. The TopologySelectorTerm type implements a subset of the NodeSelectorTerm.
    /// </summary>
    [JsonPropertyName("preference")]
    public required IoK8SApiCoreV1NodeSelectorTerm Preference { get; init; }

    /// <summary>
    /// Weight associated with matching the corresponding nodeSelectorTerm, in the range 1-100.
    /// </summary>
    [JsonPropertyName("weight")]
    public required int Weight { get; init; }
}
