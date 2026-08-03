using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// LimitRangeItem defines a min/max usage limit for any resource that matches on kind.
/// </summary>
public record IoK8SApiCoreV1LimitRangeItem
{
    /// <summary>
    /// Default resource requirement limit value by resource name if resource limit is omitted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("default")]
    public IReadOnlyDictionary<string, string>? Default { get; init; }

    /// <summary>
    /// DefaultRequest is the default resource requirement request value by resource name if resource request is omitted.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("defaultRequest")]
    public IReadOnlyDictionary<string, string>? DefaultRequest { get; init; }

    /// <summary>
    /// Max usage constraints on this kind by resource name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("max")]
    public IReadOnlyDictionary<string, string>? Max { get; init; }

    /// <summary>
    /// MaxLimitRequestRatio if specified, the named resource must have a request and limit that are both non-zero where limit divided by request is less than or equal to the enumerated value; this represents the max burst for the named resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxLimitRequestRatio")]
    public IReadOnlyDictionary<string, string>? MaxLimitRequestRatio { get; init; }

    /// <summary>
    /// Min usage constraints on this kind by resource name.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("min")]
    public IReadOnlyDictionary<string, string>? Min { get; init; }

    /// <summary>
    /// Type of resource that this limit applies to.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
}
