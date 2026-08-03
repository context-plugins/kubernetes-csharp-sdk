using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// LimitResponse defines how to handle requests that can not be executed right now.
/// </summary>
public record IoK8SApiFlowcontrolV1LimitResponse
{
    /// <summary>
    /// QueuingConfiguration holds the configuration parameters for queuing
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("queuing")]
    public IoK8SApiFlowcontrolV1QueuingConfiguration? Queuing { get; init; }

    /// <summary>
    /// <c>type</c> is "Queue" or "Reject". "Queue" means that requests that can not be executed upon arrival are held in a queue until they can be executed or a queuing limit is reached. "Reject" means that requests that can not be executed upon arrival are rejected. Required.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
}
