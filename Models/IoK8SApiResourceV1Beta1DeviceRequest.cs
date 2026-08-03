using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// DeviceRequest is a request for devices required for a claim. This is typically a request for a single resource like a device, but can also ask for several identical devices.
/// </summary>
public record IoK8SApiResourceV1Beta1DeviceRequest
{
    /// <summary>
    /// AdminAccess indicates that this is a claim for administrative access to the device(s). Claims with AdminAccess are expected to be used for monitoring or other management services for a device.  They ignore all ordinary claims to the device with respect to access modes and any resource allocations.
    /// <para>
    /// This field can only be set when deviceClassName is set and no subrequests are specified in the firstAvailable list.
    /// </para>
    /// <para>
    /// This is an alpha field and requires enabling the DRAAdminAccess feature gate. Admin access is disabled if this field is unset or set to false, otherwise it is enabled.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("adminAccess")]
    public bool? AdminAccess { get; init; }

    /// <summary>
    /// AllocationMode and its related fields define how devices are allocated to satisfy this request. Supported values are:
    /// <para>
    /// - ExactCount: This request is for a specific number of devices.
    ///   This is the default. The exact number is provided in the
    ///   count field.
    /// </para>
    /// <para>
    /// - All: This request is for all of the matching devices in a pool.
    ///   At least one device must exist on the node for the allocation to succeed.
    ///   Allocation will fail if some devices are already allocated,
    ///   unless adminAccess is requested.
    /// </para>
    /// <para>
    /// If AllocationMode is not specified, the default mode is ExactCount. If the mode is ExactCount and count is not specified, the default count is one. Any other requests must specify this field.
    /// </para>
    /// <para>
    /// This field can only be set when deviceClassName is set and no subrequests are specified in the firstAvailable list.
    /// </para>
    /// <para>
    /// More modes may get added in the future. Clients must refuse to handle requests with unknown modes.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allocationMode")]
    public string? AllocationMode { get; init; }

    /// <summary>
    /// CapacityRequirements defines the capacity requirements for a specific device request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacity")]
    public IoK8SApiResourceV1Beta1CapacityRequirements? Capacity { get; init; }

    /// <summary>
    /// Count is used only when the count mode is "ExactCount". Must be greater than zero. If AllocationMode is ExactCount and this field is not specified, the default is one.
    /// <para>
    /// This field can only be set when deviceClassName is set and no subrequests are specified in the firstAvailable list.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("count")]
    public long? Count { get; init; }

    /// <summary>
    /// DerivedAttributes defines a set of virtual attributes computed via CEL expressions for each candidate device. These virtual attributes can be referenced in <c>.devices.constraints</c> to align and match different devices (e.g., co-allocating a GPU and a NIC on the same NUMA node) even if their drivers publish different attributes. Derived attributes are not available via <c>device.attributes</c> in the CEL environment when evaluating selector expressions.
    /// <para>
    /// Derived attributes allow you to extract, transform, or normalize topology information (such as extracting a NUMA index from a complex topology string or renaming a vendor-specific attribute) into a common virtual attribute name at scheduling time. The scheduler then evaluates these virtual attributes exactly like static attributes when matching constraints.
    /// </para>
    /// <para>
    /// Every derived attribute defined in this list must be referenced by at least one MatchAttribute or DistinctAttribute constraint in the <c>.devices.constraints</c> list.
    /// </para>
    /// <para>
    /// The maximum number of derived attributes is 32.
    /// </para>
    /// <para>
    /// This is an alpha field and requires enabling the DRADerivedAttributes feature gate.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("derivedAttributes")]
    public IReadOnlyList<IoK8SApiResourceV1Beta1DeviceDerivedAttribute>? DerivedAttributes { get; init; }

    /// <summary>
    /// DeviceClassName references a specific DeviceClass, which can define additional configuration and selectors to be inherited by this request.
    /// <para>
    /// A class is required if no subrequests are specified in the firstAvailable list and no class can be set if subrequests are specified in the firstAvailable list. Which classes are available depends on the cluster.
    /// </para>
    /// <para>
    /// Administrators may use this to restrict which devices may get requested by only installing classes with selectors for permitted devices. If users are free to request anything without restrictions, then administrators can create an empty DeviceClass for users to reference.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deviceClassName")]
    public string? DeviceClassName { get; init; }

    /// <summary>
    /// FirstAvailable contains subrequests, of which exactly one will be satisfied by the scheduler to satisfy this request. It tries to satisfy them in the order in which they are listed here. So if there are two entries in the list, the scheduler will only check the second one if it determines that the first one cannot be used.
    /// <para>
    /// This field may only be set in the entries of DeviceClaim.Requests.
    /// </para>
    /// <para>
    /// DRA does not yet implement scoring, so the scheduler will select the first set of devices that satisfies all the requests in the claim. And if the requirements can be satisfied on more than one node, other scheduling features will determine which node is chosen. This means that the set of devices allocated to a claim might not be the optimal set available to the cluster. Scoring will be implemented later.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("firstAvailable")]
    public IReadOnlyList<IoK8SApiResourceV1Beta1DeviceSubRequest>? FirstAvailable { get; init; }

    /// <summary>
    /// Name can be used to reference this request in a pod.spec.containers[].resources.claims entry and in a constraint of the claim.
    /// <para>
    /// Must be a DNS label and unique among all DeviceRequests in a ResourceClaim.
    /// </para>
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// Selectors define criteria which must be satisfied by a specific device in order for that device to be considered for this request. All selectors must be satisfied for a device to be considered.
    /// <para>
    /// This field can only be set when deviceClassName is set and no subrequests are specified in the firstAvailable list.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("selectors")]
    public IReadOnlyList<IoK8SApiResourceV1Beta1DeviceSelector>? Selectors { get; init; }

    /// <summary>
    /// If specified, the request's tolerations.
    /// <para>
    /// Tolerations for NoSchedule are required to allocate a device which has a taint with that effect. The same applies to NoExecute.
    /// </para>
    /// <para>
    /// In addition, should any of the allocated devices get tainted with NoExecute after allocation and that effect is not tolerated, then all pods consuming the ResourceClaim get deleted to evict them. The scheduler will not let new pods reserve the claim while it has these tainted devices. Once all pods are evicted, the claim will get deallocated.
    /// </para>
    /// <para>
    /// The maximum number of tolerations is 16.
    /// </para>
    /// <para>
    /// This field can only be set when deviceClassName is set and no subrequests are specified in the firstAvailable list.
    /// </para>
    /// <para>
    /// This is a beta field and requires enabling the DRADeviceTaints feature gate.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tolerations")]
    public IReadOnlyList<IoK8SApiResourceV1Beta1DeviceToleration>? Tolerations { get; init; }
}
