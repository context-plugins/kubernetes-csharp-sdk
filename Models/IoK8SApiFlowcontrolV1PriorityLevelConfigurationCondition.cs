using System;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PriorityLevelConfigurationCondition defines the condition of priority level.
/// </summary>
public record IoK8SApiFlowcontrolV1PriorityLevelConfigurationCondition
{
    /// <summary>
    /// Time is a wrapper around time.Time which supports correct marshaling to YAML and JSON.  Wrappers are provided for many of the factory methods that the time package offers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastTransitionTime")]
    public DateTimeOffset? LastTransitionTime { get; init; }

    /// <summary>
    /// <c>message</c> is a human-readable message indicating details about last transition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    /// <summary>
    /// <c>reason</c> is a unique, one-word, CamelCase reason for the condition's last transition.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }

    /// <summary>
    /// <c>status</c> is the status of the condition. Should be specified and set to one of True, False, Unknown.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// <c>type</c> is the type of the condition. Required.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
}
