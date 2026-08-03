using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// A topology selector requirement is a selector that matches given label. This is an alpha feature and may change in the future.
/// </summary>
public record IoK8SApiCoreV1TopologySelectorLabelRequirement
{
    /// <summary>
    /// The label key that the selector applies to.
    /// </summary>
    [JsonPropertyName("key")]
    public required string Key { get; init; }

    /// <summary>
    /// An array of string values. One value must match the label to be selected. Each entry in Values is ORed.
    /// </summary>
    [JsonPropertyName("values")]
    public required IReadOnlyList<string> Values { get; init; }
}
