using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Information about the condition of a component.
/// </summary>
public record IoK8SApiCoreV1ComponentCondition
{
    /// <summary>
    /// Condition error code for a component. For example, a health check error code.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("error")]
    public string? Error { get; init; }

    /// <summary>
    /// Message about the condition for a component. For example, information about a health check.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    /// <summary>
    /// Status of the condition for a component. Valid values for "Healthy": "True", "False", or "Unknown".
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status { get; init; }

    /// <summary>
    /// Type of condition for a component. Valid value: "Healthy"
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
}
