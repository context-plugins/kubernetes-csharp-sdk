using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// DeviceClaimConfiguration is used for configuration parameters in DeviceClaim.
/// </summary>
public record IoK8SApiResourceV1Beta2DeviceClaimConfiguration
{
    /// <summary>
    /// OpaqueDeviceConfiguration contains configuration parameters for a driver in a format defined by the driver vendor.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("opaque")]
    public IoK8SApiResourceV1Beta2OpaqueDeviceConfiguration? Opaque { get; init; }

    /// <summary>
    /// Requests lists the names of requests where the configuration applies. If empty, it applies to all requests.
    /// <para>
    /// References to subrequests must include the name of the main request and may include the subrequest using the format &lt;main request&gt;[/&lt;subrequest&gt;]. If just the main request is given, the configuration applies to all subrequests.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("requests")]
    public IReadOnlyList<string>? Requests { get; init; }
}
