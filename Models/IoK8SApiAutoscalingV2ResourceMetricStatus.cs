using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ResourceMetricStatus indicates the current value of a resource metric known to Kubernetes, as specified in requests and limits, describing each pod in the current scale target (e.g. CPU or memory).  Such metrics are built in to Kubernetes, and have special scaling options on top of those available to normal per-pod metrics using the "pods" source.
/// </summary>
public record IoK8SApiAutoscalingV2ResourceMetricStatus
{
    /// <summary>
    /// MetricValueStatus holds the current value for a metric
    /// </summary>
    [JsonPropertyName("current")]
    public required IoK8SApiAutoscalingV2MetricValueStatus Current { get; init; }

    /// <summary>
    /// name is the name of the resource in question.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }
}
