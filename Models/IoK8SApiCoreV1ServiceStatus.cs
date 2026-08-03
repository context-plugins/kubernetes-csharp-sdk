using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ServiceStatus represents the current status of a service.
/// </summary>
public record IoK8SApiCoreV1ServiceStatus
{
    /// <summary>
    /// Current service state
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditions")]
    public IReadOnlyList<IoK8SApimachineryPkgApisMetaV1Condition>? Conditions { get; init; }

    /// <summary>
    /// LoadBalancerStatus represents the status of a load-balancer.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("loadBalancer")]
    public IoK8SApiCoreV1LoadBalancerStatus? LoadBalancer { get; init; }
}
