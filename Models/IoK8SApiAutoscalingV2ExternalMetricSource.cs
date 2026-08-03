using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ExternalMetricSource indicates how to scale on a metric not associated with any Kubernetes object (for example length of queue in cloud messaging service, or QPS from loadbalancer running outside of cluster).
/// </summary>
public record IoK8SApiAutoscalingV2ExternalMetricSource
{
    /// <summary>
    /// MetricIdentifier defines the name and optionally selector for a metric
    /// </summary>
    [JsonPropertyName("metric")]
    public required IoK8SApiAutoscalingV2MetricIdentifier Metric { get; init; }

    /// <summary>
    /// MetricTarget defines the target value, average value, or average utilization of a specific metric
    /// </summary>
    [JsonPropertyName("target")]
    public required IoK8SApiAutoscalingV2MetricTarget Target { get; init; }
}
