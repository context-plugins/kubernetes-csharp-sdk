using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// EndpointAddress is a tuple that describes single IP address. Deprecated: This API is deprecated in v1.33+.
/// </summary>
public record IoK8SApiCoreV1EndpointAddress
{
    /// <summary>
    /// The Hostname of this endpoint
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hostname")]
    public string? Hostname { get; init; }

    /// <summary>
    /// The IP of this endpoint. May not be loopback (127.0.0.0/8 or ::1), link-local (169.254.0.0/16 or fe80::/10), or link-local multicast (224.0.0.0/24 or ff02::/16).
    /// </summary>
    [JsonPropertyName("ip")]
    public required string Ip { get; init; }

    /// <summary>
    /// Optional: Node hosting this endpoint. This can be used to determine endpoints local to a node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nodeName")]
    public string? NodeName { get; init; }

    /// <summary>
    /// ObjectReference contains enough information to let you inspect or modify the referred object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("targetRef")]
    public IoK8SApiCoreV1ObjectReference? TargetRef { get; init; }
}
