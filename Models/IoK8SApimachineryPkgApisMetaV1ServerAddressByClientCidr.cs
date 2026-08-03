using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ServerAddressByClientCIDR helps the client to determine the server address that they should use, depending on the clientCIDR that they match.
/// </summary>
public record IoK8SApimachineryPkgApisMetaV1ServerAddressByClientCidr
{
    /// <summary>
    /// The CIDR with which clients can match their IP to figure out the server address that they should use.
    /// </summary>
    [JsonPropertyName("clientCIDR")]
    public required string ClientCidr { get; init; }

    /// <summary>
    /// Address of this server, suitable for a client that matches the above CIDR. This can be a hostname, hostname:port, IP or IP:port.
    /// </summary>
    [JsonPropertyName("serverAddress")]
    public required string ServerAddress { get; init; }
}
