using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ObjectMetricStatus indicates the current value of a metric describing a kubernetes object (for example, hits-per-second on an Ingress object).
/// </summary>
public record IoK8SApiAutoscalingV2ObjectMetricStatus
{
    /// <summary>
    /// MetricValueStatus holds the current value for a metric
    /// </summary>
    [JsonPropertyName("current")]
    public required IoK8SApiAutoscalingV2MetricValueStatus Current { get; init; }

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
}
