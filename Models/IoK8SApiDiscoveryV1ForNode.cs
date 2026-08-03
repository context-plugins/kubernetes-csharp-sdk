using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ForNode provides information about which nodes should consume this endpoint.
/// </summary>
public record IoK8SApiDiscoveryV1ForNode
{
    /// <summary>
    /// name represents the name of the node.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }
}
