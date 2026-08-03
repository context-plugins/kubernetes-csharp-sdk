using System;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// current status of a horizontal pod autoscaler
/// </summary>
public record IoK8SApiAutoscalingV1HorizontalPodAutoscalerStatus
{
    /// <summary>
    /// currentCPUUtilizationPercentage is the current average CPU utilization over all pods, represented as a percentage of requested CPU, e.g. 70 means that an average pod is using now 70% of its requested CPU.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentCPUUtilizationPercentage")]
    public int? CurrentCpuutilizationPercentage { get; init; }

    /// <summary>
    /// currentReplicas is the current number of replicas of pods managed by this autoscaler.
    /// </summary>
    [JsonPropertyName("currentReplicas")]
    public required int CurrentReplicas { get; init; }

    /// <summary>
    /// desiredReplicas is the  desired number of replicas of pods managed by this autoscaler.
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
