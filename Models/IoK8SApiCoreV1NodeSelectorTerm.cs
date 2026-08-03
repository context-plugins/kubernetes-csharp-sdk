using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// A null or empty node selector term matches no objects. The requirements of them are ANDed. The TopologySelectorTerm type implements a subset of the NodeSelectorTerm.
/// </summary>
public record IoK8SApiCoreV1NodeSelectorTerm
{
    /// <summary>
    /// A list of node selector requirements by node's labels.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchExpressions")]
    public IReadOnlyList<IoK8SApiCoreV1NodeSelectorRequirement>? MatchExpressions { get; init; }

    /// <summary>
    /// A list of node selector requirements by node's fields.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchFields")]
    public IReadOnlyList<IoK8SApiCoreV1NodeSelectorRequirement>? MatchFields { get; init; }
}
