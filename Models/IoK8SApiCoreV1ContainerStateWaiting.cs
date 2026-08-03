using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ContainerStateWaiting is a waiting state of a container.
/// </summary>
public record IoK8SApiCoreV1ContainerStateWaiting
{
    /// <summary>
    /// Message regarding why the container is not yet running.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("message")]
    public string? Message { get; init; }

    /// <summary>
    /// (brief) reason the container is not yet running.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }
}
