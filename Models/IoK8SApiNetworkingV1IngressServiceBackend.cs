using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// IngressServiceBackend references a Kubernetes Service as a Backend.
/// </summary>
public record IoK8SApiNetworkingV1IngressServiceBackend
{
    /// <summary>
    /// name is the referenced service. The service must exist in the same namespace as the Ingress object.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// ServiceBackendPort is the service port being referenced.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("port")]
    public IoK8SApiNetworkingV1ServiceBackendPort? Port { get; init; }
}
