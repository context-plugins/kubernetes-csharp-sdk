using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// A scoped-resource selector requirement is a selector that contains values, a scope name, and an operator that relates the scope name and values.
/// </summary>
public record IoK8SApiCoreV1ScopedResourceSelectorRequirement
{
    /// <summary>
    /// Represents a scope's relationship to a set of values. Valid operators are In, NotIn, Exists, DoesNotExist.
    /// </summary>
    [JsonPropertyName("operator")]
    public required string Operator { get; init; }

    /// <summary>
    /// The name of the scope that the selector applies to.
    /// </summary>
    [JsonPropertyName("scopeName")]
    public required string ScopeName { get; init; }

    /// <summary>
    /// An array of string values. If the operator is In or NotIn, the values array must be non-empty. If the operator is Exists or DoesNotExist, the values array must be empty. This array is replaced during a strategic merge patch.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("values")]
    public IReadOnlyList<string>? Values { get; init; }
}
