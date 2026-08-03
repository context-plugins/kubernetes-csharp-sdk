using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// IngressLoadBalancerStatus represents the status of a load-balancer.
/// </summary>
public record IoK8SApiNetworkingV1IngressLoadBalancerStatus
{
    /// <summary>
    /// ingress is a list containing ingress points for the load-balancer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ingress")]
    public IReadOnlyList<IoK8SApiNetworkingV1IngressLoadBalancerIngress>? Ingress { get; init; }
}
