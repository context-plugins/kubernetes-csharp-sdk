using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// HostAlias holds the mapping between IP and hostnames that will be injected as an entry in the pod's hosts file.
/// </summary>
public record IoK8SApiCoreV1HostAlias
{
    /// <summary>
    /// Hostnames for the above IP address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hostnames")]
    public IReadOnlyList<string>? Hostnames { get; init; }

    /// <summary>
    /// IP address of the host file entry.
    /// </summary>
    [JsonPropertyName("ip")]
    public required string Ip { get; init; }
}
