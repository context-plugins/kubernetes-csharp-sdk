using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// MutatingAdmissionPolicyBindingSpec is the specification of the MutatingAdmissionPolicyBinding.
/// </summary>
public record IoK8SApiAdmissionregistrationV1Alpha1MutatingAdmissionPolicyBindingSpec
{
    /// <summary>
    /// MatchResources decides whether to run the admission control policy on an object based on whether it meets the match criteria. The exclude rules take precedence over include rules (if a resource matches both, it is excluded)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchResources")]
    public IoK8SApiAdmissionregistrationV1Alpha1MatchResources? MatchResources { get; init; }

    /// <summary>
    /// ParamRef describes how to locate the params to be used as input to expressions of rules applied by a policy binding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paramRef")]
    public IoK8SApiAdmissionregistrationV1Alpha1ParamRef? ParamRef { get; init; }

    /// <summary>
    /// policyName references a MutatingAdmissionPolicy name which the MutatingAdmissionPolicyBinding binds to. If the referenced resource does not exist, this binding is considered invalid and will be ignored Required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("policyName")]
    public string? PolicyName { get; init; }
}
