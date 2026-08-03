using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// NodeSwapStatus represents swap memory information.
/// </summary>
public record IoK8SApiCoreV1NodeSwapStatus
{
    /// <summary>
    /// Total amount of swap memory in bytes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacity")]
    public long? Capacity { get; init; }
}
