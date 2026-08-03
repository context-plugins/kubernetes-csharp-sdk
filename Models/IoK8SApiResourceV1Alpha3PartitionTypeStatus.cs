using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PartitionTypeStatus reports allocatability for a single partition type, identified by the value of a grouping attribute.
/// </summary>
public record IoK8SApiResourceV1Alpha3PartitionTypeStatus
{
    /// <summary>
    /// Allocatable is the number of additional devices of this partition type that could still be allocated given current shared-counter consumption.
    /// </summary>
    [JsonPropertyName("allocatable")]
    public required int Allocatable { get; init; }

    /// <summary>
    /// Attribute is the fully qualified name of the device attribute whose value groups this entry. It is the PartitionTypeAttribute declared by the devices' own slice, or the default named in the request when their slice declares none.
    /// </summary>
    [JsonPropertyName("attribute")]
    public required string Attribute { get; init; }

    /// <summary>
    /// Total is the number of devices of this partition type in the pool.
    /// </summary>
    [JsonPropertyName("total")]
    public required int Total { get; init; }

    /// <summary>
    /// Type is the partition type value (e.g. "Full" or "Half").
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
}
