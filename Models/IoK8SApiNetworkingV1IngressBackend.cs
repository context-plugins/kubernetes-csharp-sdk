using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// IngressBackend describes all endpoints for a given service and port.
/// </summary>
public record IoK8SApiNetworkingV1IngressBackend
{
    /// <summary>
    /// TypedLocalObjectReference contains enough information to let you locate the typed referenced object inside the same namespace.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resource")]
    public IoK8SApiCoreV1TypedLocalObjectReference? Resource { get; init; }

    /// <summary>
    /// IngressServiceBackend references a Kubernetes Service as a Backend.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("service")]
    public IoK8SApiNetworkingV1IngressServiceBackend? Service { get; init; }
}
