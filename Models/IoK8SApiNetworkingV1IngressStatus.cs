using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// IngressStatus describe the current state of the Ingress.
/// </summary>
public record IoK8SApiNetworkingV1IngressStatus
{
    /// <summary>
    /// IngressLoadBalancerStatus represents the status of a load-balancer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("loadBalancer")]
    public IoK8SApiNetworkingV1IngressLoadBalancerStatus? LoadBalancer { get; init; }
}
