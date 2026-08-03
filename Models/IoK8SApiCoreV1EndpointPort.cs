using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// EndpointPort is a tuple that describes a single port. Deprecated: This API is deprecated in v1.33+.
/// </summary>
public record IoK8SApiCoreV1EndpointPort
{
    /// <summary>
    /// The application protocol for this port. This is used as a hint for implementations to offer richer behavior for protocols that they understand. This field follows standard Kubernetes label syntax. Valid values are either:
    /// <list type="bullet">
    ///   <item><description>Un-prefixed protocol names - reserved for IANA standard service names (as per RFC-6335 and https://www.iana.org/assignments/service-names).</description></item>
    /// </list>
    /// <list type="bullet">
    ///   <item><description>Kubernetes-defined prefixed names:
    ///     <list type="bullet">
    ///       <item><description>'kubernetes.io/h2c' - HTTP/2 prior knowledge over cleartext as described in https://www.rfc-editor.org/rfc/rfc9113.html#name-starting-http-2-with-prior-</description></item>
    ///       <item><description>'kubernetes.io/ws'  - WebSocket over cleartext as described in https://www.rfc-editor.org/rfc/rfc6455</description></item>
    ///       <item><description>'kubernetes.io/wss' - WebSocket over TLS as described in https://www.rfc-editor.org/rfc/rfc6455</description></item>
    ///     </list>
    ///   </description></item>
    /// </list>
    /// <list type="bullet">
    ///   <item><description>Other protocols should use implementation-defined prefixed names such as mycompany.com/my-custom-protocol.</description></item>
    /// </list>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("appProtocol")]
    public string? AppProtocol { get; init; }

    /// <summary>
    /// The name of this port.  This must match the 'name' field in the corresponding ServicePort. Must be a DNS_LABEL. Optional only if one port is defined.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The port number of the endpoint.
    /// </summary>
    [JsonPropertyName("port")]
    public required int Port { get; init; }

    /// <summary>
    /// The IP protocol for this port. Must be UDP, TCP, or SCTP. Default is TCP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("protocol")]
    public string? Protocol { get; init; }
}
