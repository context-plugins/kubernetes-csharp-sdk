using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// specification of a horizontal pod autoscaler.
/// </summary>
public record IoK8SApiAutoscalingV1HorizontalPodAutoscalerSpec
{
    /// <summary>
    /// maxReplicas is the upper limit for the number of pods that can be set by the autoscaler; cannot be smaller than MinReplicas.
    /// </summary>
    [JsonPropertyName("maxReplicas")]
    public required int MaxReplicas { get; init; }

    /// <summary>
    /// minReplicas is the lower limit for the number of replicas to which the autoscaler can scale down.  It defaults to 1 pod.  minReplicas is allowed to be 0 if the alpha feature gate HPAScaleToZero is enabled and at least one Object or External metric is configured.  Scaling is active as long as at least one metric value is available.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minReplicas")]
    public int? MinReplicas { get; init; }

    /// <summary>
    /// CrossVersionObjectReference contains enough information to let you identify the referred resource.
    /// </summary>
    [JsonPropertyName("scaleTargetRef")]
    public required IoK8SApiAutoscalingV1CrossVersionObjectReference ScaleTargetRef { get; init; }

    /// <summary>
    /// targetCPUUtilizationPercentage is the target average CPU utilization (represented as a percentage of requested CPU) over all the pods; if not specified the default autoscaling policy will be used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetCPUUtilizationPercentage")]
    public int? TargetCpuutilizationPercentage { get; init; }
}
