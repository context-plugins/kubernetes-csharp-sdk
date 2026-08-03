using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// HostIP represents a single IP address allocated to the host.
/// </summary>
public record IoK8SApiCoreV1HostIp
{
    /// <summary>
    /// IP is the IP address assigned to the host
    /// </summary>
    [JsonPropertyName("ip")]
    public required string Ip { get; init; }
}
