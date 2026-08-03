using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ServiceCIDRStatus describes the current state of the ServiceCIDR.
/// </summary>
public record IoK8SApiNetworkingV1ServiceCidrstatus
{
    /// <summary>
    /// conditions holds an array of metav1.Condition that describe the state of the ServiceCIDR. Current service state
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditions")]
    public IReadOnlyList<IoK8SApimachineryPkgApisMetaV1Condition>? Conditions { get; init; }
}
