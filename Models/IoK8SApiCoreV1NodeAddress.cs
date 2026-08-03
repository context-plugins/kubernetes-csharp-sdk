using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// NodeAddress contains information for the node's address.
/// </summary>
public record IoK8SApiCoreV1NodeAddress
{
    /// <summary>
    /// The node address.
    /// </summary>
    [JsonPropertyName("address")]
    public required string Address { get; init; }

    /// <summary>
    /// Node address type, one of Hostname, ExternalIP or InternalIP.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
}
