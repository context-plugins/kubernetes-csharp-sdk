using System;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// The node this Taint is attached to has the "effect" on any pod that does not tolerate the Taint.
/// </summary>
public record IoK8SApiCoreV1Taint
{
    /// <summary>
    /// Required. The effect of the taint on pods that do not tolerate the taint. Valid effects are NoSchedule, PreferNoSchedule and NoExecute.
    /// </summary>
    [JsonPropertyName("effect")]
    public required string Effect { get; init; }

    /// <summary>
    /// Required. The taint key to be applied to a node.
    /// </summary>
    [JsonPropertyName("key")]
    public required string Key { get; init; }

    /// <summary>
    /// Time is a wrapper around time.Time which supports correct marshaling to YAML and JSON.  Wrappers are provided for many of the factory methods that the time package offers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeAdded")]
    public DateTimeOffset? TimeAdded { get; init; }

    /// <summary>
    /// The taint value corresponding to the taint key.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public string? Value { get; init; }
}
