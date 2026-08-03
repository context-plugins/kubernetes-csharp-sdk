using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// SleepAction describes a "sleep" action.
/// </summary>
public record IoK8SApiCoreV1SleepAction
{
    /// <summary>
    /// Seconds is the number of seconds to sleep.
    /// </summary>
    [JsonPropertyName("seconds")]
    public required long Seconds { get; init; }
}
