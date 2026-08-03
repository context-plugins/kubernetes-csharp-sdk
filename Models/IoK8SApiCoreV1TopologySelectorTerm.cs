using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// A topology selector term represents the result of label queries. A null or empty topology selector term matches no objects. The requirements of them are ANDed. It provides a subset of functionality as NodeSelectorTerm. This is an alpha feature and may change in the future.
/// </summary>
public record IoK8SApiCoreV1TopologySelectorTerm
{
    /// <summary>
    /// A list of topology selector requirements by labels.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchLabelExpressions")]
    public IReadOnlyList<IoK8SApiCoreV1TopologySelectorLabelRequirement>? MatchLabelExpressions { get; init; }
}
