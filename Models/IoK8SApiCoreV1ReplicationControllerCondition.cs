using System;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ReplicationControllerCondition describes the state of a replication controller at a certain point.
/// </summary>
public record IoK8SApiCoreV1ReplicationControllerCondition
{
    /// <summary>
    /// Time is a wrapper around time.Time which supports correct marshaling to YAML and JSON.  Wrappers are provided for many of the factory methods that the time package offers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastTransitionTime")]
    public DateTimeOffset? LastTransitionTime { get; init; }

    /// <summary>
    /// A human readable message indicating details about the transition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    /// <summary>
    /// The reason for the condition's last transition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// Status of the condition, one of True, False, Unknown.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>
    /// Type of replication controller condition.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
}
