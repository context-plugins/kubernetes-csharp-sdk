using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// CounterSet defines a named set of counters that are available to be used by devices defined in the ResourcePool.
/// <para>
/// The counters are not allocatable by themselves, but can be referenced by devices. When a device is allocated, the portion of counters it uses will no longer be available for use by other devices.
/// </para>
/// </summary>
public record IoK8SApiResourceV1Beta2CounterSet
{
    /// <summary>
    /// Counters defines the set of counters for this CounterSet The name of each counter must be unique in that set and must be a DNS label.
    /// <para>
    /// The maximum number of counters is 32.
    /// </para>
    /// </summary>
    [JsonPropertyName("counters")]
    public required IReadOnlyDictionary<string, IoK8SApiResourceV1Beta2Counter> Counters { get; init; }

    /// <summary>
    /// Name defines the name of the counter set. It must be a DNS label.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }
}
