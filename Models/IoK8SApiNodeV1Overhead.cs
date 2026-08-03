using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Overhead structure represents the resource overhead associated with running a pod.
/// </summary>
public record IoK8SApiNodeV1Overhead
{
    /// <summary>
    /// podFixed represents the fixed resource overhead associated with running a pod.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("podFixed")]
    public IReadOnlyDictionary<string, string>? PodFixed { get; init; }
}
