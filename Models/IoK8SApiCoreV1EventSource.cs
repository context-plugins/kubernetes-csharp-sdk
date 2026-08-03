using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// EventSource contains information for an event.
/// </summary>
public record IoK8SApiCoreV1EventSource
{
    /// <summary>
    /// Component from which the event is generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("component")]
    public string? Component { get; init; }

    /// <summary>
    /// Node name on which the event is generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("host")]
    public string? Host { get; init; }
}
