using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PodIP represents a single IP address allocated to the pod.
/// </summary>
public record IoK8SApiCoreV1PodIp
{
    /// <summary>
    /// IP is the IP address assigned to the pod
    /// </summary>
    [JsonPropertyName("ip")]
    public required string Ip { get; init; }
}
