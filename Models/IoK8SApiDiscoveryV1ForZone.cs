using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ForZone provides information about which zones should consume this endpoint.
/// </summary>
public record IoK8SApiDiscoveryV1ForZone
{
    /// <summary>
    /// name represents the name of the zone.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }
}
