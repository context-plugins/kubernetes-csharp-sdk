using System;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// NamespaceCondition contains details about state of namespace.
/// </summary>
public record IoK8SApiCoreV1NamespaceCondition
{
    /// <summary>
    /// Time is a wrapper around time.Time which supports correct marshaling to YAML and JSON.  Wrappers are provided for many of the factory methods that the time package offers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastTransitionTime")]
    public DateTimeOffset? LastTransitionTime { get; init; }

    /// <summary>
    /// Human-readable message indicating details about last transition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    /// <summary>
    /// Unique, one-word, CamelCase reason for the condition's last transition.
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
    /// Type of namespace controller condition.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
}
