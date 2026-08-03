using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ResourceSliceSpec contains the information published by the driver in one ResourceSlice.
/// </summary>
public record IoK8SApiResourceV1Beta1ResourceSliceSpec
{
    /// <summary>
    /// AllNodes indicates that all nodes have access to the resources in the pool.
    /// <para>
    /// Exactly one of NodeName, NodeSelector, AllNodes, and PerDeviceNodeSelection must be set.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allNodes")]
    public bool? AllNodes { get; init; }

    /// <summary>
    /// Devices lists some or all of the devices in this pool.
    /// <para>
    /// Must not have more than 128 entries. If any device uses taints or consumes counters the limit is 64.
    /// </para>
    /// <para>
    /// Only one of Devices and SharedCounters can be set in a ResourceSlice.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("devices")]
    public IReadOnlyList<IoK8SApiResourceV1Beta1Device>? Devices { get; init; }

    /// <summary>
    /// Driver identifies the DRA driver providing the capacity information. A field selector can be used to list only ResourceSlice objects with a certain driver name.
    /// <para>
    /// Must be a DNS subdomain and should end with a DNS domain owned by the vendor of the driver. It should use only lower case characters. This field is immutable.
    /// </para>
    /// </summary>
    [JsonPropertyName("driver")]
    public required string Driver { get; init; }

    /// <summary>
    /// NodeName identifies the node which provides the resources in this pool. A field selector can be used to list only ResourceSlice objects belonging to a certain node.
    /// <para>
    /// This field can be used to limit access from nodes to ResourceSlices with the same node name. It also indicates to autoscalers that adding new nodes of the same type as some old node might also make new resources available.
    /// </para>
    /// <para>
    /// Exactly one of NodeName, NodeSelector, AllNodes, and PerDeviceNodeSelection must be set. This field is immutable.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nodeName")]
    public string? NodeName { get; init; }

    /// <summary>
    /// A node selector represents the union of the results of one or more label queries over a set of nodes; that is, it represents the OR of the selectors represented by the node selector terms.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nodeSelector")]
    public IoK8SApiCoreV1NodeSelector? NodeSelector { get; init; }

    /// <summary>
    /// PartitionTypeAttribute names a string device attribute (by fully qualified name, e.g. "gpu.example.com/profile") whose value labels each device with its partition type, such as "Full" or "Half" for a MIG-style GPU.
    /// <para>
    /// When set, every partitionable device in the slice must carry the attribute and devices sharing a value must share the same ConsumesCounters cost.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("partitionTypeAttribute")]
    public string? PartitionTypeAttribute { get; init; }

    /// <summary>
    /// PerDeviceNodeSelection defines whether the access from nodes to resources in the pool is set on the ResourceSlice level or on each device. If it is set to true, every device defined the ResourceSlice must specify this individually.
    /// <para>
    /// Exactly one of NodeName, NodeSelector, AllNodes, and PerDeviceNodeSelection must be set.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("perDeviceNodeSelection")]
    public bool? PerDeviceNodeSelection { get; init; }

    /// <summary>
    /// ResourcePool describes the pool that ResourceSlices belong to.
    /// </summary>
    [JsonPropertyName("pool")]
    public required IoK8SApiResourceV1Beta1ResourcePool Pool { get; init; }

    /// <summary>
    /// SharedCounters defines a list of counter sets, each of which has a name and a list of counters available.
    /// <para>
    /// The names of the counter sets must be unique in the ResourcePool.
    /// </para>
    /// <para>
    /// Only one of Devices and SharedCounters can be set in a ResourceSlice.
    /// </para>
    /// <para>
    /// The maximum number of counter sets is 8.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("sharedCounters")]
    public IReadOnlyList<IoK8SApiResourceV1Beta1CounterSet>? SharedCounters { get; init; }

    /// <summary>
    /// SkipNodeOperations lists node-local resource operations (gRPC calls) that will be skipped for the devices in this slice when determining whether operations are necessary on the node. If all allocated devices for a driver in a claim skip an operation, that gRPC call will be skipped. Valid values are:
    /// <para>
    /// - "NodePrepareResources": NodePrepareResources gRPC calls are skipped. This
    ///   value cannot be specified unless "NodeUnprepareResources" is also listed
    ///   (or "*" is specified).
    /// - "NodeUnprepareResources": NodeUnprepareResources gRPC calls are skipped. - "*": All node-local resource operations are skipped.
    /// </para>
    /// <para>
    /// Other values may be added in the future. The kubelet must ignore unknown values.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("skipNodeOperations")]
    public IReadOnlyList<string>? SkipNodeOperations { get; init; }
}
