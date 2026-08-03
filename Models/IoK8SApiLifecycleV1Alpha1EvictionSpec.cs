using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// EvictionSpec is a specification of an Eviction.
/// </summary>
public record IoK8SApiLifecycleV1Alpha1EvictionSpec
{
    /// <summary>
    /// EvictionTarget contains a reference to an object that should be evicted.
    /// </summary>
    [JsonPropertyName("target")]
    public required IoK8SApiLifecycleV1Alpha1EvictionTarget Target { get; init; }
}
