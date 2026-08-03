using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Device represents one individual hardware instance that can be selected based on its attributes. Besides the name, exactly one field must be set.
/// </summary>
public record IoK8SApiResourceV1Beta2Device
{
    /// <summary>
    /// AllNodes indicates that all nodes have access to the device.
    /// <para>
    /// Must only be set if Spec.PerDeviceNodeSelection is set to true. At most one of NodeName, NodeSelector and AllNodes can be set.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allNodes")]
    public bool? AllNodes { get; init; }

    /// <summary>
    /// AllowMultipleAllocations marks whether the device is allowed to be allocated to multiple DeviceRequests.
    /// <para>
    /// If AllowMultipleAllocations is set to true, the device can be allocated more than once, and all of its capacity is consumable, regardless of whether the requestPolicy is defined or not.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allowMultipleAllocations")]
    public bool? AllowMultipleAllocations { get; init; }

    /// <summary>
    /// Attributes defines the set of attributes for this device. The name of each attribute must be unique in that set.
    /// <para>
    /// The maximum number of attributes and capacities combined is 32.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attributes")]
    public IReadOnlyDictionary<string, IoK8SApiResourceV1Beta2DeviceAttribute>? Attributes { get; init; }

    /// <summary>
    /// BindingConditions defines the conditions for proceeding with binding. All of these conditions must be set in the per-device status conditions with a value of True to proceed with binding the pod to the node while scheduling the pod.
    /// <para>
    /// The maximum number of binding conditions is 4.
    /// </para>
    /// <para>
    /// The conditions must be a valid condition type string.
    /// </para>
    /// <para>
    /// This is a beta field and requires enabling the DRADeviceBindingConditions and DRAResourceClaimDeviceStatus feature gates.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bindingConditions")]
    public IReadOnlyList<string>? BindingConditions { get; init; }

    /// <summary>
    /// BindingFailureConditions defines the conditions for binding failure. They may be set in the per-device status conditions. If any is set to "True", a binding failure occurred.
    /// <para>
    /// The maximum number of binding failure conditions is 4.
    /// </para>
    /// <para>
    /// The conditions must be a valid condition type string.
    /// </para>
    /// <para>
    /// This is a beta field and requires enabling the DRADeviceBindingConditions and DRAResourceClaimDeviceStatus feature gates.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bindingFailureConditions")]
    public IReadOnlyList<string>? BindingFailureConditions { get; init; }

    /// <summary>
    /// BindsToNode indicates if the usage of an allocation involving this device has to be limited to exactly the node that was chosen when allocating the claim. If set to true, the scheduler will set the ResourceClaim.Status.Allocation.NodeSelector to match the node where the allocation was made.
    /// <para>
    /// This is a beta field and requires enabling the DRADeviceBindingConditions and DRAResourceClaimDeviceStatus feature gates.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("bindsToNode")]
    public bool? BindsToNode { get; init; }

    /// <summary>
    /// Capacity defines the set of capacities for this device. The name of each capacity must be unique in that set.
    /// <para>
    /// The maximum number of attributes and capacities combined is 32.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacity")]
    public IReadOnlyDictionary<string, IoK8SApiResourceV1Beta2DeviceCapacity>? Capacity { get; init; }

    /// <summary>
    /// ConsumesCounters defines a list of references to sharedCounters and the set of counters that the device will consume from those counter sets.
    /// <para>
    /// There can only be a single entry per counterSet.
    /// </para>
    /// <para>
    /// The maximum number of device counter consumptions per device is 2.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("consumesCounters")]
    public IReadOnlyList<IoK8SApiResourceV1Beta2DeviceCounterConsumption>? ConsumesCounters { get; init; }

    /// <summary>
    /// Name is unique identifier among all devices managed by the driver in the pool. It must be a DNS label.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// NodeAllocatableResources defines the mapping of node resources that are managed by the DRA driver exposing this device. This includes resources currently reported in v1.Node <c>status.allocatable</c> that are not extended resources (see https://kubernetes.io/docs/concepts/configuration/manage-resources-containers/#extended-resources). Examples include "cpu", "memory", "ephemeral-storage", and hugepages. In addition to standard requests made through the Pod <c>spec</c>, these resources can also be requested through claims and allocated by the DRA driver. For example, a CPU DRA driver might allocate exclusive CPUs or auxiliary node memory dependencies of an accelerator device. The keys of this map are the node-allocatable resource names (e.g., "cpu", "memory"). Extended resource names are not permitted as keys.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nodeAllocatableResources")]
    public IReadOnlyDictionary<string, IoK8SApiResourceV1Beta2NodeAllocatableResource>? NodeAllocatableResources { get; init; }

    /// <summary>
    /// NodeName identifies the node where the device is available.
    /// <para>
    /// Must only be set if Spec.PerDeviceNodeSelection is set to true. At most one of NodeName, NodeSelector and AllNodes can be set.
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
    /// If specified, these are the driver-defined taints.
    /// <para>
    /// The maximum number of taints is 16. If taints are set for any device in a ResourceSlice, then the maximum number of allowed devices per ResourceSlice is 64 instead of 128.
    /// </para>
    /// <para>
    /// This is a beta field and requires enabling the DRADeviceTaints feature gate.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("taints")]
    public IReadOnlyList<IoK8SApiResourceV1Beta2DeviceTaint>? Taints { get; init; }
}
