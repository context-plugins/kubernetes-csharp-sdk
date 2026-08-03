using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// LoadBalancerStatus represents the status of a load-balancer.
/// </summary>
public record IoK8SApiCoreV1LoadBalancerStatus
{
    /// <summary>
    /// Ingress is a list containing ingress points for the load-balancer. Traffic intended for the service should be sent to these ingress points.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ingress")]
    public IReadOnlyList<IoK8SApiCoreV1LoadBalancerIngress>? Ingress { get; init; }
}
