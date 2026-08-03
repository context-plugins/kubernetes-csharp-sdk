using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// DeviceTaintRuleStatus provides information about an on-going pod eviction.
/// </summary>
public record IoK8SApiResourceV1Alpha3DeviceTaintRuleStatus
{
    /// <summary>
    /// Conditions provide information about the state of the DeviceTaintRule and the cluster at some point in time, in a machine-readable and human-readable format.
    /// <para>
    /// The following condition is currently defined as part of this API, more may get added: - Type: EvictionInProgress - Status: True if there are currently pods which need to be evicted, False otherwise
    ///   (includes the effects which don't cause eviction).
    /// - Reason: not specified, may change - Message: includes information about number of pending pods and already evicted pods
    ///   in a human-readable format, updated periodically, may change
    /// </para>
    /// <para>
    /// For <c>effect: None</c>, the condition above gets set once for each change to the spec, with the message containing information about what would happen if the effect was <c>NoExecute</c>. This feedback can be used to decide whether changing the effect to <c>NoExecute</c> will work as intended. It only gets set once to avoid having to constantly update the status.
    /// </para>
    /// <para>
    /// Must have 8 or fewer entries.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditions")]
    public IReadOnlyList<IoK8SApimachineryPkgApisMetaV1Condition>? Conditions { get; init; }
}
