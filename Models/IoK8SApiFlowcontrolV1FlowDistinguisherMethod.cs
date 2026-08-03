using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// FlowDistinguisherMethod specifies the method of a flow distinguisher.
/// </summary>
public record IoK8SApiFlowcontrolV1FlowDistinguisherMethod
{
    /// <summary>
    /// <c>type</c> is the type of flow distinguisher method The supported types are "ByUser" and "ByNamespace". Required.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
}
