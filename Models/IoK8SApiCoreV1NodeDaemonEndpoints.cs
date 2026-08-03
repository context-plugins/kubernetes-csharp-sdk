using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// NodeDaemonEndpoints lists ports opened by daemons running on the Node.
/// </summary>
public record IoK8SApiCoreV1NodeDaemonEndpoints
{
    /// <summary>
    /// DaemonEndpoint contains information about a single Daemon endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kubeletEndpoint")]
    public IoK8SApiCoreV1DaemonEndpoint? KubeletEndpoint { get; init; }
}
