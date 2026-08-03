using System;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Condition contains details for one aspect of the current state of this API Resource.
/// </summary>
public record IoK8SApimachineryPkgApisMetaV1Condition
{
    /// <summary>
    /// Time is a wrapper around time.Time which supports correct marshaling to YAML and JSON.  Wrappers are provided for many of the factory methods that the time package offers.
    /// </summary>
    [JsonPropertyName("lastTransitionTime")]
    public required DateTimeOffset LastTransitionTime { get; init; }

    /// <summary>
    /// message is a human readable message indicating details about the transition. This may be an empty string.
    /// </summary>
    [JsonPropertyName("message")]
    public required string Message { get; init; }

    /// <summary>
    /// observedGeneration represents the .metadata.generation that the condition was set based upon. For instance, if .metadata.generation is currently 12, but the .status.conditions[x].observedGeneration is 9, the condition is out of date with respect to the current state of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("observedGeneration")]
    public long? ObservedGeneration { get; init; }

    /// <summary>
    /// reason contains a programmatic identifier indicating the reason for the condition's last transition. Producers of specific condition types may define expected values and meanings for this field, and whether the values are considered a guaranteed API. The value should be a CamelCase string. This field may not be empty.
    /// </summary>
    [JsonPropertyName("reason")]
    public required string Reason { get; init; }

    /// <summary>
    /// status of the condition, one of True, False, Unknown.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>
    /// type of condition in CamelCase or in foo.example.com/CamelCase.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
}
