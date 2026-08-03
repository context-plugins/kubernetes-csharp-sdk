using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PodsMetricStatus indicates the current value of a metric describing each pod in the current scale target (for example, transactions-processed-per-second).
/// </summary>
public record IoK8SApiAutoscalingV2PodsMetricStatus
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
