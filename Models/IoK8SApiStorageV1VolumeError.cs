using System;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// VolumeError captures an error encountered during a volume operation.
/// </summary>
public record IoK8SApiStorageV1VolumeError
{
    /// <summary>
    /// errorCode is a numeric gRPC code representing the error encountered during Attach or Detach operations.
    /// <para>
    /// This field requires the MutableCSINodeAllocatableCount feature gate being enabled to be set.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("errorCode")]
    public int? ErrorCode { get; init; }

    /// <summary>
    /// message represents the error encountered during Attach or Detach operation. This string may be logged, so it should not contain sensitive information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    /// <summary>
    /// Time is a wrapper around time.Time which supports correct marshaling to YAML and JSON.  Wrappers are provided for many of the factory methods that the time package offers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("time")]
    public DateTimeOffset? Time { get; init; }
}
