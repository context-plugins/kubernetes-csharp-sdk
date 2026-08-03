using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// EvictionTarget contains a reference to an object that should be evicted.
/// </summary>
public record IoK8SApiLifecycleV1Alpha1EvictionTarget
{
    /// <summary>
    /// EvictionPodReference contains enough information to locate the referenced pod inside the same namespace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pod")]
    public IoK8SApiLifecycleV1Alpha1EvictionPodReference? Pod { get; init; }
}
