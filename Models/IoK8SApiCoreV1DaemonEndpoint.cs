using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// DaemonEndpoint contains information about a single Daemon endpoint.
/// </summary>
public record IoK8SApiCoreV1DaemonEndpoint
{
    /// <summary>
    /// Port number of the given endpoint.
    /// </summary>
    [JsonPropertyName("Port")]
    public required int Port { get; init; }
}
