using System;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// APIServiceCondition describes the state of an APIService at a particular point
/// </summary>
public record IoK8SKubeAggregatorPkgApisApiregistrationV1ApiserviceCondition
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
    /// Status is the status of the condition. Can be True, False, Unknown.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>
    /// Type is the type of the condition.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
}
