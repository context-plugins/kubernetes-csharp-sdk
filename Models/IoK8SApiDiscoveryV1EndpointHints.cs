using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// EndpointHints provides hints describing how an endpoint should be consumed.
/// </summary>
public record IoK8SApiDiscoveryV1EndpointHints
{
    /// <summary>
    /// forNodes indicates the node(s) this endpoint should be consumed by when using topology aware routing. May contain a maximum of 8 entries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("forNodes")]
    public IReadOnlyList<IoK8SApiDiscoveryV1ForNode>? ForNodes { get; init; }

    /// <summary>
    /// forZones indicates the zone(s) this endpoint should be consumed by when using topology aware routing. May contain a maximum of 8 entries.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("forZones")]
    public IReadOnlyList<IoK8SApiDiscoveryV1ForZone>? ForZones { get; init; }
}
