using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ContainerResourceMetricSource indicates how to scale on a resource metric known to Kubernetes, as specified in requests and limits, describing each pod in the current scale target (e.g. CPU or memory).  The values will be averaged together before being compared to the target.  Such metrics are built in to Kubernetes, and have special scaling options on top of those available to normal per-pod metrics using the "pods" source.  Only one "target" type should be set.
/// </summary>
public record IoK8SApiAutoscalingV2ContainerResourceMetricSource
{
    /// <summary>
    /// container is the name of the container in the pods of the scaling target
    /// </summary>
    [JsonPropertyName("container")]
    public required string Container { get; init; }

    /// <summary>
    /// name is the name of the resource in question.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// MetricTarget defines the target value, average value, or average utilization of a specific metric
    /// </summary>
    [JsonPropertyName("target")]
    public required IoK8SApiAutoscalingV2MetricTarget Target { get; init; }
}
