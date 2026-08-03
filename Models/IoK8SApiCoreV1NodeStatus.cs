using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// NodeStatus is information about the current status of a node.
/// </summary>
public record IoK8SApiCoreV1NodeStatus
{
    /// <summary>
    /// List of addresses reachable to the node. Queried from cloud provider, if available. More info: https://kubernetes.io/docs/reference/node/node-status/#addresses Note: This field is declared as mergeable, but the merge key is not sufficiently unique, which can cause data corruption when it is merged. Callers should instead use a full-replacement patch. See https://pr.k8s.io/79391 for an example. Consumers should assume that addresses can change during the lifetime of a Node. However, there are some exceptions where this may not be possible, such as Pods that inherit a Node's address in its own status or consumers of the downward API (status.hostIP).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("addresses")]
    public IReadOnlyList<IoK8SApiCoreV1NodeAddress>? Addresses { get; init; }

    /// <summary>
    /// Allocatable represents the resources of a node that are available for scheduling. Defaults to Capacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allocatable")]
    public IReadOnlyDictionary<string, string>? Allocatable { get; init; }

    /// <summary>
    /// Capacity represents the total resources of a node. More info: https://kubernetes.io/docs/reference/node/node-status/#capacity
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacity")]
    public IReadOnlyDictionary<string, string>? Capacity { get; init; }

    /// <summary>
    /// Conditions is an array of current observed node conditions. More info: https://kubernetes.io/docs/reference/node/node-status/#condition
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditions")]
    public IReadOnlyList<IoK8SApiCoreV1NodeCondition>? Conditions { get; init; }

    /// <summary>
    /// NodeConfigStatus describes the status of the config assigned by Node.Spec.ConfigSource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("config")]
    public IoK8SApiCoreV1NodeConfigStatus? Config { get; init; }

    /// <summary>
    /// NodeDaemonEndpoints lists ports opened by daemons running on the Node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("daemonEndpoints")]
    public IoK8SApiCoreV1NodeDaemonEndpoints? DaemonEndpoints { get; init; }

    /// <summary>
    /// DeclaredFeatures represents the features related to feature gates that are declared by the node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("declaredFeatures")]
    public IReadOnlyList<string>? DeclaredFeatures { get; init; }

    /// <summary>
    /// NodeFeatures describes the set of features implemented by the CRI implementation. The features contained in the NodeFeatures should depend only on the cri implementation independent of runtime handlers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("features")]
    public IoK8SApiCoreV1NodeFeatures? Features { get; init; }

    /// <summary>
    /// List of container images on this node
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("images")]
    public IReadOnlyList<IoK8SApiCoreV1ContainerImage>? Images { get; init; }

    /// <summary>
    /// NodeSystemInfo is a set of ids/uuids to uniquely identify the node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nodeInfo")]
    public IoK8SApiCoreV1NodeSystemInfo? NodeInfo { get; init; }

    /// <summary>
    /// NodePhase is the recently observed lifecycle phase of the node. More info: https://kubernetes.io/docs/concepts/nodes/node/#phase The field is never populated, and now is deprecated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("phase")]
    public string? Phase { get; init; }

    /// <summary>
    /// The available runtime handlers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runtimeHandlers")]
    public IReadOnlyList<IoK8SApiCoreV1NodeRuntimeHandler>? RuntimeHandlers { get; init; }

    /// <summary>
    /// List of volumes that are attached to the node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumesAttached")]
    public IReadOnlyList<IoK8SApiCoreV1AttachedVolume>? VolumesAttached { get; init; }

    /// <summary>
    /// List of attachable volumes in use (mounted) by the node.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumesInUse")]
    public IReadOnlyList<string>? VolumesInUse { get; init; }
}
