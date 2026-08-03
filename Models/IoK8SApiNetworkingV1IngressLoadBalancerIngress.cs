using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// IngressLoadBalancerIngress represents the status of a load-balancer ingress point.
/// </summary>
public record IoK8SApiNetworkingV1IngressLoadBalancerIngress
{
    /// <summary>
    /// hostname is set for load-balancer ingress points that are DNS based.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hostname")]
    public string? Hostname { get; init; }

    /// <summary>
    /// ip is set for load-balancer ingress points that are IP based.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ip")]
    public string? Ip { get; init; }

    /// <summary>
    /// ports provides information about the ports exposed by this LoadBalancer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ports")]
    public IReadOnlyList<IoK8SApiNetworkingV1IngressPortStatus>? Ports { get; init; }
}
