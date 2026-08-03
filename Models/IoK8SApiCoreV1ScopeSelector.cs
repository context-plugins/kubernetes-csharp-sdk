using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// A scope selector represents the AND of the selectors represented by the scoped-resource selector requirements.
/// </summary>
public record IoK8SApiCoreV1ScopeSelector
{
    /// <summary>
    /// A list of scope selector requirements by scope of the resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchExpressions")]
    public IReadOnlyList<IoK8SApiCoreV1ScopedResourceSelectorRequirement>? MatchExpressions { get; init; }
}
