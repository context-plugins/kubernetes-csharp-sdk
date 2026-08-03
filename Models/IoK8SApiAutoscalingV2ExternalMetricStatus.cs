using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ExternalMetricStatus indicates the current value of a global metric not associated with any Kubernetes object.
/// </summary>
public record IoK8SApiAutoscalingV2ExternalMetricStatus
{
    /// <summary>
    /// MetricValueStatus holds the current value for a metric
    /// </summary>
    [JsonPropertyName("current")]
    public required IoK8SApiAutoscalingV2MetricValueStatus Current { get; init; }

    /// <summary>
    /// MetricIdentifier defines the name and optionally selector for a metric
    /// </summary>
    [JsonPropertyName("metric")]
    public required IoK8SApiAutoscalingV2MetricIdentifier Metric { get; init; }
}
