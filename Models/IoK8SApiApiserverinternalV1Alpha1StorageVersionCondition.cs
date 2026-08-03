using System;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Describes the state of the storageVersion at a certain point.
/// </summary>
public record IoK8SApiApiserverinternalV1Alpha1StorageVersionCondition
{
    /// <summary>
    /// Time is a wrapper around time.Time which supports correct marshaling to YAML and JSON.  Wrappers are provided for many of the factory methods that the time package offers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastTransitionTime")]
    public DateTimeOffset? LastTransitionTime { get; init; }

    /// <summary>
    /// message is a human readable string indicating details about the transition.
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message { get; init; }

    /// <summary>
    /// observedGeneration represents the .metadata.generation that the condition was set based upon, if field is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("observedGeneration")]
    public long? ObservedGeneration { get; init; }

    /// <summary>
    /// reason for the condition's last transition.
    /// </summary>
    [JsonPropertyName("reason")]
    public required string Reason { get; init; }

    /// <summary>
    /// status of the condition, one of True, False, Unknown.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>
    /// type of the condition.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
}
