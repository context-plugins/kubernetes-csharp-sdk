using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// TCPSocketAction describes an action based on opening a socket
/// </summary>
public record IoK8SApiCoreV1TcpsocketAction
{
    /// <summary>
    /// Optional: Host name to connect to, defaults to the pod IP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("host")]
    public string? Host { get; init; }

    /// <summary>
    /// IntOrString is a type that can hold an int32 or a string.  When used in JSON or YAML marshalling and unmarshalling, it produces or consumes the inner type.  This allows you to have, for example, a JSON field that can accept a name or number.
    /// </summary>
    [JsonPropertyName("port")]
    public required string Port { get; init; }
}
