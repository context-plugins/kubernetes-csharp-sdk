using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PodReadinessGate contains the reference to a pod condition
/// </summary>
public record IoK8SApiCoreV1PodReadinessGate
{
    /// <summary>
    /// ConditionType refers to a condition in the pod's condition list with matching type.
    /// </summary>
    [JsonPropertyName("conditionType")]
    public required string ConditionType { get; init; }
}
