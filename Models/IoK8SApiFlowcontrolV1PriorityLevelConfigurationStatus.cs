using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PriorityLevelConfigurationStatus represents the current state of a "request-priority".
/// </summary>
public record IoK8SApiFlowcontrolV1PriorityLevelConfigurationStatus
{
    /// <summary>
    /// <c>conditions</c> is the current state of "request-priority".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditions")]
    public IReadOnlyList<IoK8SApiFlowcontrolV1PriorityLevelConfigurationCondition>? Conditions { get; init; }
}
