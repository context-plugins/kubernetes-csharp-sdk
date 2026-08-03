using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// DeviceAllocationResult is the result of allocating devices.
/// </summary>
public record IoK8SApiResourceV1Beta1DeviceAllocationResult
{
    /// <summary>
    /// This field is a combination of all the claim and class configuration parameters. Drivers can distinguish between those based on a flag.
    /// <para>
    /// This includes configuration parameters for drivers which have no allocated devices in the result because it is up to the drivers which configuration parameters they support. They can silently ignore unknown configuration parameters.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("config")]
    public IReadOnlyList<IoK8SApiResourceV1Beta1DeviceAllocationConfiguration>? Config { get; init; }

    /// <summary>
    /// Results lists all allocated devices.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("results")]
    public IReadOnlyList<IoK8SApiResourceV1Beta1DeviceRequestAllocationResult>? Results { get; init; }
}
