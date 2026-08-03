using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// NodeConfigSource specifies a source of node configuration. Exactly one subfield (excluding metadata) must be non-nil. This API is deprecated since 1.22
/// </summary>
public record IoK8SApiCoreV1NodeConfigSource
{
    /// <summary>
    /// ConfigMapNodeConfigSource contains the information to reference a ConfigMap as a config source for the Node. This API is deprecated since 1.22: https://git.k8s.io/enhancements/keps/sig-node/281-dynamic-kubelet-configuration
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configMap")]
    public IoK8SApiCoreV1ConfigMapNodeConfigSource? ConfigMap { get; init; }
}
