using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ResourceClaimSpec defines what is being requested in a ResourceClaim and how to configure it.
/// </summary>
public record IoK8SApiResourceV1Beta1ResourceClaimSpec
{
    /// <summary>
    /// DeviceClaim defines how to request devices with a ResourceClaim.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("devices")]
    public IoK8SApiResourceV1Beta1DeviceClaim? Devices { get; init; }
}
