using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// DeploymentStrategy describes how to replace existing pods with new ones.
/// </summary>
public record IoK8SApiAppsV1DeploymentStrategy
{
    /// <summary>
    /// Spec to control the desired behavior of rolling update.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rollingUpdate")]
    public IoK8SApiAppsV1RollingUpdateDeployment? RollingUpdate { get; init; }

    /// <summary>
    /// Type of deployment. Can be "Recreate" or "RollingUpdate". Default is RollingUpdate.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }
}
