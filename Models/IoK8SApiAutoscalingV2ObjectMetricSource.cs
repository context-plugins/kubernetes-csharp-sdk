using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ObjectMetricSource indicates how to scale on a metric describing a kubernetes object (for example, hits-per-second on an Ingress object).
/// </summary>
public record IoK8SApiAutoscalingV2ObjectMetricSource
{
    /// <summary>
    /// CrossVersionObjectReference contains enough information to let you identify the referred resource.
    /// </summary>
    [JsonPropertyName("describedObject")]
    public required IoK8SApiAutoscalingV2CrossVersionObjectReference DescribedObject { get; init; }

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
