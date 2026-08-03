using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// DeviceSelector must have exactly one field set.
/// </summary>
public record IoK8SApiResourceV1Beta2DeviceSelector
{
    /// <summary>
    /// CELDeviceSelector contains a CEL expression for selecting a device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cel")]
    public IoK8SApiResourceV1Beta2CeldeviceSelector? Cel { get; init; }
}
