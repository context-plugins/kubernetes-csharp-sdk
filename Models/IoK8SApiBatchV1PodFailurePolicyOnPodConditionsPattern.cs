using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PodFailurePolicyOnPodConditionsPattern describes a pattern for matching an actual pod condition type.
/// </summary>
public record IoK8SApiBatchV1PodFailurePolicyOnPodConditionsPattern
{
    /// <summary>
    /// Specifies the required Pod condition status. To match a pod condition it is required that the specified status equals the pod condition status. Defaults to True.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public string? Status { get; init; }

    /// <summary>
    /// Specifies the required Pod condition type. To match a pod condition it is required that specified type equals the pod condition type.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
}
