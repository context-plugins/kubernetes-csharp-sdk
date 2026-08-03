using System;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// StorageHealthCondition represents an adverse health condition reported by a CSI driver for its storage backend on a node.
/// </summary>
public record IoK8SApiStorageV1StorageHealthCondition
{
    /// <summary>
    /// accessMode is the access mode affected. Nil means all access modes are affected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessMode")]
    public string? AccessMode { get; init; }

    /// <summary>
    /// Time is a wrapper around time.Time which supports correct marshaling to YAML and JSON.  Wrappers are provided for many of the factory methods that the time package offers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastTransitionTime")]
    public DateTimeOffset? LastTransitionTime { get; init; }

    /// <summary>
    /// message is a human-readable description. Maximum permitted length of a message is 1024 characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    /// <summary>
    /// reason is a brief CamelCase machine-parseable reason. Maximum permitted length of a reason is 256 characters.
    /// </summary>
    [JsonPropertyName("reason")]
    public required string Reason { get; init; }

    /// <summary>
    /// status is the health status category. One of "StorageUnreachable", "StorageDegraded".
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>
    /// volumeMode is the volume mode affected. Nil means both are affected.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumeMode")]
    public string? VolumeMode { get; init; }
}
