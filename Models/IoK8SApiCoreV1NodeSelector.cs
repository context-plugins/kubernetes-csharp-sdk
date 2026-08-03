using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// A node selector represents the union of the results of one or more label queries over a set of nodes; that is, it represents the OR of the selectors represented by the node selector terms.
/// </summary>
public record IoK8SApiCoreV1NodeSelector
{
    /// <summary>
    /// Required. A list of node selector terms. The terms are ORed.
    /// </summary>
    [JsonPropertyName("nodeSelectorTerms")]
    public required IReadOnlyList<IoK8SApiCoreV1NodeSelectorTerm> NodeSelectorTerms { get; init; }
}
