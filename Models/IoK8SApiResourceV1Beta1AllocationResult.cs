using System;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// AllocationResult contains attributes of an allocated resource.
/// </summary>
public record IoK8SApiResourceV1Beta1AllocationResult
{
    /// <summary>
    /// Time is a wrapper around time.Time which supports correct marshaling to YAML and JSON.  Wrappers are provided for many of the factory methods that the time package offers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allocationTimestamp")]
    public DateTimeOffset? AllocationTimestamp { get; init; }

    /// <summary>
    /// DeviceAllocationResult is the result of allocating devices.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("devices")]
    public IoK8SApiResourceV1Beta1DeviceAllocationResult? Devices { get; init; }

    /// <summary>
    /// A node selector represents the union of the results of one or more label queries over a set of nodes; that is, it represents the OR of the selectors represented by the node selector terms.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nodeSelector")]
    public IoK8SApiCoreV1NodeSelector? NodeSelector { get; init; }
}
