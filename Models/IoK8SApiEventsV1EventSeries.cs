using System;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// EventSeries contain information on series of events, i.e. thing that was/is happening continuously for some time. How often to update the EventSeries is up to the event reporters. The default event reporter in "k8s.io/client-go/tools/events/event_broadcaster.go" shows how this struct is updated on heartbeats and can guide customized reporter implementations.
/// </summary>
public record IoK8SApiEventsV1EventSeries
{
    /// <summary>
    /// count is the number of occurrences in this series up to the last heartbeat time.
    /// </summary>
    [JsonPropertyName("count")]
    public required int Count { get; init; }

    /// <summary>
    /// MicroTime is version of Time with microsecond level precision.
    /// </summary>
    [JsonPropertyName("lastObservedTime")]
    public required DateTimeOffset LastObservedTime { get; init; }
}
