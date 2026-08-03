using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ContainerResourceMetricStatus indicates the current value of a resource metric known to Kubernetes, as specified in requests and limits, describing a single container in each pod in the current scale target (e.g. CPU or memory).  Such metrics are built in to Kubernetes, and have special scaling options on top of those available to normal per-pod metrics using the "pods" source.
/// </summary>
public record IoK8SApiAutoscalingV2ContainerResourceMetricStatus
{
    /// <summary>
    /// container is the name of the container in the pods of the scaling target
    /// </summary>
    [JsonPropertyName("container")]
    public required string Container { get; init; }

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
