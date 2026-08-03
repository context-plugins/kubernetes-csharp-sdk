using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ContainerRestartRule describes how a container exit is handled.
/// </summary>
public record IoK8SApiCoreV1ContainerRestartRule
{
    /// <summary>
    /// Specifies the action taken on a container exit if the requirements are satisfied. The only possible value is "Restart" to restart the container.
    /// </summary>
    [JsonPropertyName("action")]
    public required string Action { get; init; }

    /// <summary>
    /// ContainerRestartRuleOnExitCodes describes the condition for handling an exited container based on its exit codes.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("exitCodes")]
    public IoK8SApiCoreV1ContainerRestartRuleOnExitCodes? ExitCodes { get; init; }
}
