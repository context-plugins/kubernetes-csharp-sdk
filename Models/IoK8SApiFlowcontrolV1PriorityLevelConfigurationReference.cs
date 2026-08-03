using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PriorityLevelConfigurationReference contains information that points to the "request-priority" being used.
/// </summary>
public record IoK8SApiFlowcontrolV1PriorityLevelConfigurationReference
{
    /// <summary>
    /// <c>name</c> is the name of the priority level configuration being referenced Required.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }
}
