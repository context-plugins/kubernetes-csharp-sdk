using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// DeviceTaintSelector defines which device(s) a DeviceTaintRule applies to. The empty selector matches all devices. Without a selector, no devices are matched.
/// </summary>
public record IoK8SApiResourceV1Alpha3DeviceTaintSelector
{
    /// <summary>
    /// If device is set, only devices with that name are selected. This field corresponds to slice.spec.devices[].name.
    /// <para>
    /// Setting also driver and pool may be required to avoid ambiguity, but is not required.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("device")]
    public string? Device { get; init; }

    /// <summary>
    /// If driver is set, only devices from that driver are selected. This fields corresponds to slice.spec.driver.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("driver")]
    public string? Driver { get; init; }

    /// <summary>
    /// If pool is set, only devices in that pool are selected.
    /// <para>
    /// Also setting the driver name may be useful to avoid ambiguity when different drivers use the same pool name, but this is not required because selecting pools from different drivers may also be useful, for example when drivers with node-local devices use the node name as their pool name.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("pool")]
    public string? Pool { get; init; }
}
