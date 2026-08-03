using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// DeviceCounterConsumption defines a set of counters that a device will consume from a CounterSet.
/// </summary>
public record IoK8SApiResourceV1Beta2DeviceCounterConsumption
{
    /// <summary>
    /// CompatibilityGroups is a list of opaque group names for this counter set consumption.
    /// <para>
    /// Devices that consume counters from the same counter set may only be allocated at the same time ("co-allocated") if they all share at least one common group: the intersection of the CompatibilityGroups of all co-allocated devices on that counter set must be non-empty. Devices that consume from different counter sets are never compared via this field.
    /// </para>
    /// <para>
    /// An unset field, an explicit nil, and an empty list are equivalent and mean "no groups": such a device is only co-allocatable with sibling devices on the same counter set that also have no groups, and is never co-allocatable with a device that declares one or more groups.
    /// </para>
    /// <para>
    /// Group names are opaque and meaningful only within the publishing driver's pool.
    /// </para>
    /// <para>
    /// The maximum number of groups is 2, and the names must be unique.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("compatibilityGroups")]
    public IReadOnlyList<string>? CompatibilityGroups { get; init; }

    /// <summary>
    /// CounterSet is the name of the set from which the counters defined will be consumed.
    /// </summary>
    [JsonPropertyName("counterSet")]
    public required string CounterSet { get; init; }

    /// <summary>
    /// Counters defines the counters that will be consumed by the device.
    /// <para>
    /// The maximum number of counters is 32.
    /// </para>
    /// </summary>
    [JsonPropertyName("counters")]
    public required IReadOnlyDictionary<string, IoK8SApiResourceV1Beta2Counter> Counters { get; init; }
}
