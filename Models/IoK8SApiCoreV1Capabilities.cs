using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Adds and removes POSIX capabilities from running containers.
/// </summary>
public record IoK8SApiCoreV1Capabilities
{
    /// <summary>
    /// Added capabilities
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("add")]
    public IReadOnlyList<string>? Add { get; init; }

    /// <summary>
    /// Removed capabilities
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("drop")]
    public IReadOnlyList<string>? Drop { get; init; }
}
