using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PodSchedulingGate is associated to a Pod to guard its scheduling.
/// </summary>
public record IoK8SApiCoreV1PodSchedulingGate
{
    /// <summary>
    /// Name of the scheduling gate. Each scheduling gate must have a unique name field.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }
}
