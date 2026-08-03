using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// FlowSchemaSpec describes how the FlowSchema's specification looks like.
/// </summary>
public record IoK8SApiFlowcontrolV1FlowSchemaSpec
{
    /// <summary>
    /// FlowDistinguisherMethod specifies the method of a flow distinguisher.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("distinguisherMethod")]
    public IoK8SApiFlowcontrolV1FlowDistinguisherMethod? DistinguisherMethod { get; init; }

    /// <summary>
    /// <c>matchingPrecedence</c> is used to choose among the FlowSchemas that match a given request. The chosen FlowSchema is among those with the numerically lowest (which we take to be logically highest) MatchingPrecedence.  Each MatchingPrecedence value must be ranged in [1,10000]. Note that if the precedence is not specified, it will be set to 1000 as default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchingPrecedence")]
    public int? MatchingPrecedence { get; init; }

    /// <summary>
    /// PriorityLevelConfigurationReference contains information that points to the "request-priority" being used.
    /// </summary>
    [JsonPropertyName("priorityLevelConfiguration")]
    public required IoK8SApiFlowcontrolV1PriorityLevelConfigurationReference PriorityLevelConfiguration { get; init; }

    /// <summary>
    /// <c>rules</c> describes which requests will match this flow schema. This FlowSchema matches a request if and only if at least one member of rules matches the request. if it is an empty slice, there will be no requests matching the FlowSchema.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rules")]
    public IReadOnlyList<IoK8SApiFlowcontrolV1PolicyRulesWithSubjects>? Rules { get; init; }
}
