using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ShareableSummaryStatus reports aggregate capacity for a pool that contains devices with AllowMultipleAllocations.
/// </summary>
public record IoK8SApiResourceV1Alpha3ShareableSummaryStatus
{
    /// <summary>
    /// Capacity reports aggregate total, consumed, and available amounts per shareable capacity key across the pool.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacity")]
    public IReadOnlyList<IoK8SApiResourceV1Alpha3ShareableCapacityStatus>? Capacity { get; init; }

    /// <summary>
    /// FullyAvailableDevices is the number of shareable devices with no capacity consumed.
    /// </summary>
    [JsonPropertyName("fullyAvailableDevices")]
    public required int FullyAvailableDevices { get; init; }

    /// <summary>
    /// PartiallyAvailableDevices is the number of shareable devices with some but not all capacity consumed.
    /// </summary>
    [JsonPropertyName("partiallyAvailableDevices")]
    public required int PartiallyAvailableDevices { get; init; }
}
