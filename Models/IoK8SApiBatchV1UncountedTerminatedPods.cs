using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// UncountedTerminatedPods holds UIDs of Pods that have terminated but haven't been accounted in Job status counters.
/// </summary>
public record IoK8SApiBatchV1UncountedTerminatedPods
{
    /// <summary>
    /// failed holds UIDs of failed Pods.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failed")]
    public IReadOnlyList<string>? Failed { get; init; }

    /// <summary>
    /// succeeded holds UIDs of succeeded Pods.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("succeeded")]
    public IReadOnlyList<string>? Succeeded { get; init; }
}
