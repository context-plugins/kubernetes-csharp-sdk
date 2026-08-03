using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// NodeSpec describes the attributes that a node is created with.
/// </summary>
public record IoK8SApiCoreV1NodeSpec
{
    /// <summary>
    /// NodeConfigSource specifies a source of node configuration. Exactly one subfield (excluding metadata) must be non-nil. This API is deprecated since 1.22
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configSource")]
    public IoK8SApiCoreV1NodeConfigSource? ConfigSource { get; init; }

    /// <summary>
    /// Deprecated. Not all kubelets will set this field. Remove field after 1.13. see: https://issues.k8s.io/61966
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalID")]
    public string? ExternalId { get; init; }

    /// <summary>
    /// PodCIDR represents the pod IP range assigned to the node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("podCIDR")]
    public string? PodCidr { get; init; }

    /// <summary>
    /// podCIDRs represents the IP ranges assigned to the node for usage by Pods on that node. If this field is specified, the 0th entry must match the podCIDR field. It may contain at most 1 value for each of IPv4 and IPv6.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("podCIDRs")]
    public IReadOnlyList<string>? PodCidrs { get; init; }

    /// <summary>
    /// NodePodPreemptionPolicy defines the node-level policies governing preemption for pods on this node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("podPreemptionPolicy")]
    public IoK8SApiCoreV1NodePodPreemptionPolicy? PodPreemptionPolicy { get; init; }

    /// <summary>
    /// ID of the node assigned by the cloud provider in the format: &lt;ProviderName&gt;://&lt;ProviderSpecificNodeID&gt;
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("providerID")]
    public string? ProviderId { get; init; }

    /// <summary>
    /// If specified, the node's taints.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taints")]
    public IReadOnlyList<IoK8SApiCoreV1Taint>? Taints { get; init; }

    /// <summary>
    /// Unschedulable controls node schedulability of new pods. By default, node is schedulable. More info: https://kubernetes.io/docs/concepts/nodes/node/#manual-node-administration
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("unschedulable")]
    public bool? Unschedulable { get; init; }
}
