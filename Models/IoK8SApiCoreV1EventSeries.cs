using System;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// EventSeries contain information on series of events, i.e. thing that was/is happening continuously for some time.
/// </summary>
public record IoK8SApiCoreV1EventSeries
{
    /// <summary>
    /// Number of occurrences in this series up to the last heartbeat time
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("count")]
    public int? Count { get; init; }

    /// <summary>
    /// MicroTime is version of Time with microsecond level precision.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastObservedTime")]
    public DateTimeOffset? LastObservedTime { get; init; }
}
