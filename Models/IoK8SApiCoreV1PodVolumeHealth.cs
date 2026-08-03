using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PodVolumeHealth contains health information for a volume used by a pod, reported by the CSI node plugin via the kubelet.
/// </summary>
public record IoK8SApiCoreV1PodVolumeHealth
{
    /// <summary>
    /// conditions is the set of adverse conditions reported by the CSI node plugin for this volume on this node. At most 16 conditions may be reported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("healthConditions")]
    public IReadOnlyList<IoK8SApiCoreV1VolumeHealthCondition>? HealthConditions { get; init; }

    /// <summary>
    /// Time is a wrapper around time.Time which supports correct marshaling to YAML and JSON.  Wrappers are provided for many of the factory methods that the time package offers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastTransitionTime")]
    public DateTimeOffset? LastTransitionTime { get; init; }

    /// <summary>
    /// name matches an entry in pod.spec.volumes.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }
}
