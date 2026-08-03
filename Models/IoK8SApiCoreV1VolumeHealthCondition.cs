using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// VolumeHealthCondition represents an adverse health condition reported for a volume.
/// </summary>
public record IoK8SApiCoreV1VolumeHealthCondition
{
    /// <summary>
    /// message is a human-readable description. Maximum permitted length of a message is 1024 bytes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    /// <summary>
    /// reason is a brief CamelCase machine-parseable reason. Together with status it forms the unique identity of a condition entry. Maximum permitted length of a reason is 256 bytes.
    /// </summary>
    [JsonPropertyName("reason")]
    public required string Reason { get; init; }

    /// <summary>
    /// status is the machine-parseable health category. Possible values: - "Inaccessible": the volume cannot be accessed. - "DataLoss": data loss has been detected on the volume. - "Degraded": the volume is functioning with reduced capability.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }
}
