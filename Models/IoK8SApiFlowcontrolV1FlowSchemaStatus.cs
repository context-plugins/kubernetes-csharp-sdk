using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// FlowSchemaStatus represents the current state of a FlowSchema.
/// </summary>
public record IoK8SApiFlowcontrolV1FlowSchemaStatus
{
    /// <summary>
    /// <c>conditions</c> is a list of the current states of FlowSchema.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditions")]
    public IReadOnlyList<IoK8SApiFlowcontrolV1FlowSchemaCondition>? Conditions { get; init; }
}
