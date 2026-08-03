using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// HorizontalPodAutoscalerBehavior configures the scaling behavior of the target in both Up and Down directions (scaleUp and scaleDown fields respectively).
/// </summary>
public record IoK8SApiAutoscalingV2HorizontalPodAutoscalerBehavior
{
    /// <summary>
    /// HPAScalingRules configures the scaling behavior for one direction via scaling Policy Rules and a configurable metric tolerance.
    /// <para>
    /// Scaling Policy Rules are applied after calculating DesiredReplicas from metrics for the HPA. They can limit the scaling velocity by specifying scaling policies. They can prevent flapping by specifying the stabilization window, so that the number of replicas is not set instantly, instead, the safest value from the stabilization window is chosen.
    /// </para>
    /// <para>
    /// The tolerance is applied to the metric values and prevents scaling too eagerly for small metric variations.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scaleDown")]
    public IoK8SApiAutoscalingV2HpascalingRules? ScaleDown { get; init; }

    /// <summary>
    /// HPAScalingRules configures the scaling behavior for one direction via scaling Policy Rules and a configurable metric tolerance.
    /// <para>
    /// Scaling Policy Rules are applied after calculating DesiredReplicas from metrics for the HPA. They can limit the scaling velocity by specifying scaling policies. They can prevent flapping by specifying the stabilization window, so that the number of replicas is not set instantly, instead, the safest value from the stabilization window is chosen.
    /// </para>
    /// <para>
    /// The tolerance is applied to the metric values and prevents scaling too eagerly for small metric variations.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scaleUp")]
    public IoK8SApiAutoscalingV2HpascalingRules? ScaleUp { get; init; }
}
