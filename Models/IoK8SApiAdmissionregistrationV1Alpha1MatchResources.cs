using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// MatchResources decides whether to run the admission control policy on an object based on whether it meets the match criteria. The exclude rules take precedence over include rules (if a resource matches both, it is excluded)
/// </summary>
public record IoK8SApiAdmissionregistrationV1Alpha1MatchResources
{
    /// <summary>
    /// excludeResourceRules describes what operations on what resources/subresources the policy should not care about. The exclude rules take precedence over include rules (if a resource matches both, it is excluded)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("excludeResourceRules")]
    public IReadOnlyList<IoK8SApiAdmissionregistrationV1Alpha1NamedRuleWithOperations>? ExcludeResourceRules { get; init; }

    /// <summary>
    /// matchPolicy defines how the "MatchResources" list is used to match incoming requests. Allowed values are "Exact" or "Equivalent".
    /// <list type="bullet">
    ///   <item><description>Exact: match a request only if it exactly matches a specified rule. For example, if deployments can be modified via apps/v1, apps/v1beta1, and extensions/v1beta1, but "rules" only included <c>apiGroups:["apps"], apiVersions:["v1"], resources: ["deployments"]</c>, the admission policy does not consider requests to apps/v1beta1 or extensions/v1beta1 API groups.</description></item>
    /// </list>
    /// <list type="bullet">
    ///   <item><description>Equivalent: match a request if modifies a resource listed in rules, even via another API group or version. For example, if deployments can be modified via apps/v1, apps/v1beta1, and extensions/v1beta1, and "rules" only included <c>apiGroups:["apps"], apiVersions:["v1"], resources: ["deployments"]</c>, the admission policy <b>does</b> consider requests made to apps/v1beta1 or extensions/v1beta1 API groups. The API server translates the request to a matched resource API if necessary.</description></item>
    /// </list>
    /// <para>
    /// Defaults to "Equivalent"
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchPolicy")]
    public string? MatchPolicy { get; init; }

    /// <summary>
    /// A label selector is a label query over a set of resources. The result of matchLabels and matchExpressions are ANDed. An empty label selector matches all objects. A null label selector matches no objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespaceSelector")]
    public IoK8SApimachineryPkgApisMetaV1LabelSelector? NamespaceSelector { get; init; }

    /// <summary>
    /// A label selector is a label query over a set of resources. The result of matchLabels and matchExpressions are ANDed. An empty label selector matches all objects. A null label selector matches no objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("objectSelector")]
    public IoK8SApimachineryPkgApisMetaV1LabelSelector? ObjectSelector { get; init; }

    /// <summary>
    /// resourceRules describes what operations on what resources/subresources the admission policy matches. The policy cares about an operation if it matches _any_ Rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceRules")]
    public IReadOnlyList<IoK8SApiAdmissionregistrationV1Alpha1NamedRuleWithOperations>? ResourceRules { get; init; }
}
