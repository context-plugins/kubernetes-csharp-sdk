using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// DeviceClaim defines how to request devices with a ResourceClaim.
/// </summary>
public record IoK8SApiResourceV1Beta2DeviceClaim
{
    /// <summary>
    /// This field holds configuration for multiple potential drivers which could satisfy requests in this claim. It is ignored while allocating the claim.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("config")]
    public IReadOnlyList<IoK8SApiResourceV1Beta2DeviceClaimConfiguration>? Config { get; init; }

    /// <summary>
    /// These constraints must be satisfied by the set of devices that get allocated for the claim.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("constraints")]
    public IReadOnlyList<IoK8SApiResourceV1Beta2DeviceConstraint>? Constraints { get; init; }

    /// <summary>
    /// Requests represent individual requests for distinct devices which must all be satisfied. If empty, nothing needs to be allocated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requests")]
    public IReadOnlyList<IoK8SApiResourceV1Beta2DeviceRequest>? Requests { get; init; }
}
