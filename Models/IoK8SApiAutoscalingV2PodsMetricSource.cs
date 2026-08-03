using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PodsMetricSource indicates how to scale on a metric describing each pod in the current scale target (for example, transactions-processed-per-second). The values will be averaged together before being compared to the target value.
/// </summary>
public record IoK8SApiAutoscalingV2PodsMetricSource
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
