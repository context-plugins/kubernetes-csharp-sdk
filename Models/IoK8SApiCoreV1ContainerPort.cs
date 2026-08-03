using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ContainerPort represents a network port in a single container.
/// </summary>
public record IoK8SApiCoreV1ContainerPort
{
    /// <summary>
    /// Number of port to expose on the pod's IP address. This must be a valid port number, 0 &lt; x &lt; 65536.
    /// </summary>
    [JsonPropertyName("containerPort")]
    public required int ContainerPort { get; init; }

    /// <summary>
    /// What host IP to bind the external port to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hostIP")]
    public string? HostIp { get; init; }

    /// <summary>
    /// Number of port to expose on the host. If specified, this must be a valid port number, 0 &lt; x &lt; 65536. If HostNetwork is specified, this must match ContainerPort. Most containers do not need this.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hostPort")]
    public int? HostPort { get; init; }

    /// <summary>
    /// If specified, this must be an IANA_SVC_NAME and unique within the pod. Each named port in a pod must have a unique name. Name for the port that can be referred to by services.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// Protocol for port. Must be UDP, TCP, or SCTP. Defaults to "TCP".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("protocol")]
    public string? Protocol { get; init; }
}
