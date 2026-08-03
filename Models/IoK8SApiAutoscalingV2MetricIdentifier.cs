using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// MetricIdentifier defines the name and optionally selector for a metric
/// </summary>
public record IoK8SApiAutoscalingV2MetricIdentifier
{
    /// <summary>
    /// name is the name of the given metric
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// A label selector is a label query over a set of resources. The result of matchLabels and matchExpressions are ANDed. An empty label selector matches all objects. A null label selector matches no objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("selector")]
    public IoK8SApimachineryPkgApisMetaV1LabelSelector? Selector { get; init; }
}
