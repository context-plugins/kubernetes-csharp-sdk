using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// DeviceClassSpec is used in a [DeviceClass] to define what can be allocated and how to configure it.
/// </summary>
public record IoK8SApiResourceV1Beta2DeviceClassSpec
{
    /// <summary>
    /// Config defines configuration parameters that apply to each device that is claimed via this class. Some classses may potentially be satisfied by multiple drivers, so each instance of a vendor configuration applies to exactly one driver.
    /// <para>
    /// They are passed to the driver, but are not considered while allocating the claim.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("config")]
    public IReadOnlyList<IoK8SApiResourceV1Beta2DeviceClassConfiguration>? Config { get; init; }

    /// <summary>
    /// ExtendedResourceName is the extended resource name for the devices of this class. The devices of this class can be used to satisfy a pod's extended resource requests. It has the same format as the name of a pod's extended resource. It should be unique among all the device classes in a cluster. If two device classes have the same name, then the class created later is picked to satisfy a pod's extended resource requests. If two classes are created at the same time, then the name of the class lexicographically sorted first is picked.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("extendedResourceName")]
    public string? ExtendedResourceName { get; init; }

    /// <summary>
    /// Each selector must be satisfied by a device which is claimed via this class.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("selectors")]
    public IReadOnlyList<IoK8SApiResourceV1Beta2DeviceSelector>? Selectors { get; init; }
}
