using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// AggregationRule describes how to locate ClusterRoles to aggregate into the ClusterRole
/// </summary>
public record IoK8SApiRbacV1AggregationRule
{
    /// <summary>
    /// clusterRoleSelectors holds a list of selectors which will be used to find ClusterRoles and create the rules. If any of the selectors match, then the ClusterRole's permissions will be added
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clusterRoleSelectors")]
    public IReadOnlyList<IoK8SApimachineryPkgApisMetaV1LabelSelector>? ClusterRoleSelectors { get; init; }
}
