using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ScaleSpec describes the attributes of a scale subresource.
/// </summary>
public record IoK8SApiAutoscalingV1ScaleSpec
{
    /// <summary>
    /// replicas is the desired number of instances for the scaled object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("replicas")]
    public int? Replicas { get; init; }
}
