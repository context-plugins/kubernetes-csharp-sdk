using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// StatefulSetUpdateStrategy indicates the strategy that the StatefulSet controller will use to perform updates. It includes any additional parameters necessary to perform the update for the indicated strategy.
/// </summary>
public record IoK8SApiAppsV1StatefulSetUpdateStrategy
{
    /// <summary>
    /// RollingUpdateStatefulSetStrategy is used to communicate parameter for RollingUpdateStatefulSetStrategyType.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rollingUpdate")]
    public IoK8SApiAppsV1RollingUpdateStatefulSetStrategy? RollingUpdate { get; init; }

    /// <summary>
    /// Type indicates the type of the StatefulSetUpdateStrategy. Default is RollingUpdate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }
}
