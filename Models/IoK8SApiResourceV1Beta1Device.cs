using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Device represents one individual hardware instance that can be selected based on its attributes. Besides the name, exactly one field must be set.
/// </summary>
public record IoK8SApiResourceV1Beta1Device
{
    /// <summary>
    /// BasicDevice defines one device instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("basic")]
    public IoK8SApiResourceV1Beta1BasicDevice? Basic { get; init; }

    /// <summary>
    /// Name is unique identifier among all devices managed by the driver in the pool. It must be a DNS label.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }
}
