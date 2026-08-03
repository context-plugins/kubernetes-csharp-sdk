using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// DeviceTaintRuleSpec specifies the selector and one taint.
/// </summary>
public record IoK8SApiResourceV1Alpha3DeviceTaintRuleSpec
{
    /// <summary>
    /// DeviceTaintSelector defines which device(s) a DeviceTaintRule applies to. The empty selector matches all devices. Without a selector, no devices are matched.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deviceSelector")]
    public IoK8SApiResourceV1Alpha3DeviceTaintSelector? DeviceSelector { get; init; }

    /// <summary>
    /// The device this taint is attached to has the "effect" on any claim which does not tolerate the taint and, through the claim, to pods using the claim.
    /// </summary>
    [JsonPropertyName("taint")]
    public required IoK8SApiResourceV1Alpha3DeviceTaint Taint { get; init; }
}
