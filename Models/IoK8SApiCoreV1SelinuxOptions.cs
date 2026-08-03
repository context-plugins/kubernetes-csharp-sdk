using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// SELinuxOptions are the labels to be applied to the container
/// </summary>
public record IoK8SApiCoreV1SelinuxOptions
{
    /// <summary>
    /// Level is SELinux level label that applies to the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("level")]
    public string? Level { get; init; }

    /// <summary>
    /// Role is a SELinux role label that applies to the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("role")]
    public string? Role { get; init; }

    /// <summary>
    /// Type is a SELinux type label that applies to the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public string? Type { get; init; }

    /// <summary>
    /// User is a SELinux user label that applies to the container.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("user")]
    public string? User { get; init; }
}
