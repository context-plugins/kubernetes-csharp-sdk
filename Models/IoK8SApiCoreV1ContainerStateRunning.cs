using System;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ContainerStateRunning is a running state of a container.
/// </summary>
public record IoK8SApiCoreV1ContainerStateRunning
{
    /// <summary>
    /// Time is a wrapper around time.Time which supports correct marshaling to YAML and JSON.  Wrappers are provided for many of the factory methods that the time package offers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startedAt")]
    public DateTimeOffset? StartedAt { get; init; }
}
