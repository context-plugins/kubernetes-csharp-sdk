using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// DeviceClassConfiguration is used in DeviceClass.
/// </summary>
public record IoK8SApiResourceV1Beta1DeviceClassConfiguration
{
    /// <summary>
    /// OpaqueDeviceConfiguration contains configuration parameters for a driver in a format defined by the driver vendor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("opaque")]
    public IoK8SApiResourceV1Beta1OpaqueDeviceConfiguration? Opaque { get; init; }
}
