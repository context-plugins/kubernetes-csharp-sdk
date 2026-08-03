using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// NetworkDeviceData provides network-related details for the allocated device. This information may be filled by drivers or other components to configure or identify the device within a network context.
/// </summary>
public record IoK8SApiResourceV1Beta1NetworkDeviceData
{
    /// <summary>
    /// HardwareAddress represents the hardware address (e.g. MAC Address) of the device's network interface.
    /// <para>
    /// Must not be longer than 128 bytes.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hardwareAddress")]
    public string? HardwareAddress { get; init; }

    /// <summary>
    /// InterfaceName specifies the name of the network interface associated with the allocated device. This might be the name of a physical or virtual network interface being configured in the pod.
    /// <para>
    /// Must not be longer than 256 bytes.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("interfaceName")]
    public string? InterfaceName { get; init; }

    /// <summary>
    /// IPs lists the network addresses assigned to the device's network interface. This can include both IPv4 and IPv6 addresses. The IPs are in the CIDR notation, which includes both the address and the associated subnet mask. e.g.: "192.0.2.5/24" for IPv4 and "2001:db8::5/64" for IPv6.
    /// <para>
    /// Must not contain more than 16 entries.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ips")]
    public IReadOnlyList<string>? Ips { get; init; }
}
