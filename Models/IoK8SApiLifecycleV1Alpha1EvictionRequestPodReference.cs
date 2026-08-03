using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// EvictionRequestPodReference contains enough information to locate the referenced pod inside the same namespace.
/// </summary>
public record IoK8SApiLifecycleV1Alpha1EvictionRequestPodReference
{
    /// <summary>
    /// name of the target. This field is required.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// uid of the target. It can be found in .metadata.uid of the target and is a lowercase UUID in 8-4-4-4-12 format. This field is required.
    /// </summary>
    [JsonPropertyName("uid")]
    public required string Uid { get; init; }
}
