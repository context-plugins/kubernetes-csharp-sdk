using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// MetricSpec specifies how to scale based on a single metric (only <c>type</c> and one other matching field should be set at once).
/// </summary>
public record IoK8SApiAutoscalingV2MetricSpec
{
    /// <summary>
    /// ContainerResourceMetricSource indicates how to scale on a resource metric known to Kubernetes, as specified in requests and limits, describing each pod in the current scale target (e.g. CPU or memory).  The values will be averaged together before being compared to the target.  Such metrics are built in to Kubernetes, and have special scaling options on top of those available to normal per-pod metrics using the "pods" source.  Only one "target" type should be set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("containerResource")]
    public IoK8SApiAutoscalingV2ContainerResourceMetricSource? ContainerResource { get; init; }

    /// <summary>
    /// ExternalMetricSource indicates how to scale on a metric not associated with any Kubernetes object (for example length of queue in cloud messaging service, or QPS from loadbalancer running outside of cluster).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("external")]
    public IoK8SApiAutoscalingV2ExternalMetricSource? External { get; init; }

    /// <summary>
    /// ObjectMetricSource indicates how to scale on a metric describing a kubernetes object (for example, hits-per-second on an Ingress object).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("object")]
    public IoK8SApiAutoscalingV2ObjectMetricSource? Object { get; init; }

    /// <summary>
    /// PodsMetricSource indicates how to scale on a metric describing each pod in the current scale target (for example, transactions-processed-per-second). The values will be averaged together before being compared to the target value.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pods")]
    public IoK8SApiAutoscalingV2PodsMetricSource? Pods { get; init; }

    /// <summary>
    /// ResourceMetricSource indicates how to scale on a resource metric known to Kubernetes, as specified in requests and limits, describing each pod in the current scale target (e.g. CPU or memory).  The values will be averaged together before being compared to the target.  Such metrics are built in to Kubernetes, and have special scaling options on top of those available to normal per-pod metrics using the "pods" source.  Only one "target" type should be set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resource")]
    public IoK8SApiAutoscalingV2ResourceMetricSource? Resource { get; init; }

    /// <summary>
    /// type is the type of metric source.  It should be one of "ContainerResource", "External", "Object", "Pods" or "Resource", each mapping to a matching field in the object.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
}
