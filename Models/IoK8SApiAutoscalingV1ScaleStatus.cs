using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ScaleStatus represents the current status of a scale subresource.
/// </summary>
public record IoK8SApiAutoscalingV1ScaleStatus
{
    /// <summary>
    /// replicas is the actual number of observed instances of the scaled object.
    /// </summary>
    [JsonPropertyName("replicas")]
    public required int Replicas { get; init; }

    /// <summary>
    /// selector is the label query over pods that should match the replicas count. This is same as the label selector but in the string format to avoid introspection by clients. The string will be in the same format as the query-param syntax. More info about label selectors: https://kubernetes.io/docs/concepts/overview/working-with-objects/labels/
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("selector")]
    public string? Selector { get; init; }
}
