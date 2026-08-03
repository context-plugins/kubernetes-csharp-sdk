using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// EndpointSubset is a group of addresses with a common set of ports. The expanded set of endpoints is the Cartesian product of Addresses x Ports. For example, given:
/// <para>
/// 	{
/// 	  Addresses: [{"ip": "10.10.1.1"}, {"ip": "10.10.2.2"}],
/// 	  Ports:     [{"name": "a", "port": 8675}, {"name": "b", "port": 309}]
/// 	}
/// </para>
/// <para>
/// The resulting set of endpoints can be viewed as:
/// </para>
/// <para>
/// 	a: [ 10.10.1.1:8675, 10.10.2.2:8675 ],
/// 	b: [ 10.10.1.1:309, 10.10.2.2:309 ]
/// </para>
/// <para>
/// Deprecated: This API is deprecated in v1.33+.
/// </para>
/// </summary>
public record IoK8SApiCoreV1EndpointSubset
{
    /// <summary>
    /// IP addresses which offer the related ports that are marked as ready. These endpoints should be considered safe for load balancers and clients to utilize.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addresses")]
    public IReadOnlyList<IoK8SApiCoreV1EndpointAddress>? Addresses { get; init; }

    /// <summary>
    /// IP addresses which offer the related ports but are not currently marked as ready because they have not yet finished starting, have recently failed a readiness check, or have recently failed a liveness check.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("notReadyAddresses")]
    public IReadOnlyList<IoK8SApiCoreV1EndpointAddress>? NotReadyAddresses { get; init; }

    /// <summary>
    /// Port numbers available on the related IP addresses.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ports")]
    public IReadOnlyList<IoK8SApiCoreV1EndpointPort>? Ports { get; init; }
}
