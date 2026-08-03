using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// HorizontalPodAutoscalerStatus describes the current status of a horizontal pod autoscaler.
/// </summary>
public record IoK8SApiAutoscalingV2HorizontalPodAutoscalerStatus
{
    /// <summary>
    /// conditions is the set of conditions required for this autoscaler to scale its target, and indicates whether or not those conditions are met.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditions")]
    public IReadOnlyList<IoK8SApiAutoscalingV2HorizontalPodAutoscalerCondition>? Conditions { get; init; }

    /// <summary>
    /// currentMetrics is the last read state of the metrics used by this autoscaler.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentMetrics")]
    public IReadOnlyList<IoK8SApiAutoscalingV2MetricStatus>? CurrentMetrics { get; init; }

    /// <summary>
    /// currentReplicas is current number of replicas of pods managed by this autoscaler, as last seen by the autoscaler.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentReplicas")]
    public int? CurrentReplicas { get; init; }

    /// <summary>
    /// desiredReplicas is the desired number of replicas of pods managed by this autoscaler, as last calculated by the autoscaler.
    /// </summary>
    [JsonPropertyName("desiredReplicas")]
    public required int DesiredReplicas { get; init; }

    /// <summary>
    /// Time is a wrapper around time.Time which supports correct marshaling to YAML and JSON.  Wrappers are provided for many of the factory methods that the time package offers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastScaleTime")]
    public DateTimeOffset? LastScaleTime { get; init; }

    /// <summary>
    /// observedGeneration is the most recent generation observed by this autoscaler.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("observedGeneration")]
    public long? ObservedGeneration { get; init; }
}
