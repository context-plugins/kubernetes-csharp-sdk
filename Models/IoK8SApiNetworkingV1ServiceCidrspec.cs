using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ServiceCIDRSpec define the CIDRs the user wants to use for allocating ClusterIPs for Services.
/// </summary>
public record IoK8SApiNetworkingV1ServiceCidrspec
{
    /// <summary>
    /// cidrs defines the IP blocks in CIDR notation (e.g. "192.168.0.0/24" or "2001:db8::/64") from which to assign service cluster IPs. Max of two CIDRs is allowed, one of each IP family. This field is immutable.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cidrs")]
    public IReadOnlyList<string>? Cidrs { get; init; }
}
