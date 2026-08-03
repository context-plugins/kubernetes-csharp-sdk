using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ContainerResizePolicy represents resource resize policy for the container.
/// </summary>
public record IoK8SApiCoreV1ContainerResizePolicy
{
    /// <summary>
    /// Name of the resource to which this resource resize policy applies. Supported values: cpu, memory.
    /// </summary>
    [JsonPropertyName("resourceName")]
    public required string ResourceName { get; init; }

    /// <summary>
    /// Restart policy to apply when specified resource is resized. If not specified, it defaults to NotRequired.
    /// </summary>
    [JsonPropertyName("restartPolicy")]
    public required string RestartPolicy { get; init; }
}
