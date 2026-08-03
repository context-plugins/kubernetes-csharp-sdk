using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// IPAddressSpec describe the attributes in an IP Address.
/// </summary>
public record IoK8SApiNetworkingV1IpaddressSpec
{
    /// <summary>
    /// ParentReference describes a reference to a parent object.
    /// </summary>
    [JsonPropertyName("parentRef")]
    public required IoK8SApiNetworkingV1ParentReference ParentRef { get; init; }
}
