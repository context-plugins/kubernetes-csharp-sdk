using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// NetworkPolicyPeer describes a peer to allow traffic to/from. Only certain combinations of fields are allowed
/// </summary>
public record IoK8SApiNetworkingV1NetworkPolicyPeer
{
    /// <summary>
    /// IPBlock describes a particular CIDR (Ex. "192.168.1.0/24","2001:db8::/64") that is allowed to the pods matched by a NetworkPolicySpec's podSelector. The except entry describes CIDRs that should not be included within this rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ipBlock")]
    public IoK8SApiNetworkingV1Ipblock? IpBlock { get; init; }

    /// <summary>
    /// A label selector is a label query over a set of resources. The result of matchLabels and matchExpressions are ANDed. An empty label selector matches all objects. A null label selector matches no objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespaceSelector")]
    public IoK8SApimachineryPkgApisMetaV1LabelSelector? NamespaceSelector { get; init; }

    /// <summary>
    /// A label selector is a label query over a set of resources. The result of matchLabels and matchExpressions are ANDed. An empty label selector matches all objects. A null label selector matches no objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("podSelector")]
    public IoK8SApimachineryPkgApisMetaV1LabelSelector? PodSelector { get; init; }
}
