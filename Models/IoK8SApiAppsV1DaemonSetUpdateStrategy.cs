using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// DaemonSetUpdateStrategy is a struct used to control the update strategy for a DaemonSet.
/// </summary>
public record IoK8SApiAppsV1DaemonSetUpdateStrategy
{
    /// <summary>
    /// Spec to control the desired behavior of daemon set rolling update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rollingUpdate")]
    public IoK8SApiAppsV1RollingUpdateDaemonSet? RollingUpdate { get; init; }

    /// <summary>
    /// Type of daemon set update. Can be "RollingUpdate" or "OnDelete". Default is RollingUpdate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }
}
