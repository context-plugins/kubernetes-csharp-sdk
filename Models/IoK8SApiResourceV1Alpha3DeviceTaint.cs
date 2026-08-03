using System;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// The device this taint is attached to has the "effect" on any claim which does not tolerate the taint and, through the claim, to pods using the claim.
/// </summary>
public record IoK8SApiResourceV1Alpha3DeviceTaint
{
    /// <summary>
    /// The effect of the taint on claims that do not tolerate the taint and through such claims on the pods using them.
    /// <para>
    /// Valid effects are None, NoSchedule and NoExecute. PreferNoSchedule as used for nodes is not valid here. More effects may get added in the future. Consumers must treat unknown effects like None.
    /// </para>
    /// </summary>
    [JsonPropertyName("effect")]
    public required string Effect { get; init; }

    /// <summary>
    /// The taint key to be applied to a device. Must be a label name.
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
    /// The taint value corresponding to the taint key. Must be a label value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public string? Value { get; init; }
}
