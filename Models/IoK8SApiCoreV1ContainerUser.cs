using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ContainerUser represents user identity information
/// </summary>
public record IoK8SApiCoreV1ContainerUser
{
    /// <summary>
    /// LinuxContainerUser represents user identity information in Linux containers
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("linux")]
    public IoK8SApiCoreV1LinuxContainerUser? Linux { get; init; }
}
