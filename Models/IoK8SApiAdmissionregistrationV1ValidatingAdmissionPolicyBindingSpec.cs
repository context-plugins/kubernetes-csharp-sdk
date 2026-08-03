using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ValidatingAdmissionPolicyBindingSpec is the specification of the ValidatingAdmissionPolicyBinding.
/// </summary>
public record IoK8SApiAdmissionregistrationV1ValidatingAdmissionPolicyBindingSpec
{
    /// <summary>
    /// MatchResources decides whether to run the admission control policy on an object based on whether it meets the match criteria. The exclude rules take precedence over include rules (if a resource matches both, it is excluded)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchResources")]
    public IoK8SApiAdmissionregistrationV1MatchResources? MatchResources { get; init; }

    /// <summary>
    /// ParamRef describes how to locate the params to be used as input to expressions of rules applied by a policy binding.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paramRef")]
    public IoK8SApiAdmissionregistrationV1ParamRef? ParamRef { get; init; }

    /// <summary>
    /// policyName references a ValidatingAdmissionPolicy name which the ValidatingAdmissionPolicyBinding binds to. If the referenced resource does not exist, this binding is considered invalid and will be ignored Required.
    /// </summary>
    [JsonPropertyName("policyName")]
    public required string PolicyName { get; init; }

    /// <summary>
    /// validationActions declares how Validations of the referenced ValidatingAdmissionPolicy are enforced. If a validation evaluates to false it is always enforced according to these actions.
    /// <para>
    /// Failures defined by the ValidatingAdmissionPolicy's FailurePolicy are enforced according to these actions only if the FailurePolicy is set to Fail, otherwise the failures are ignored. This includes compilation errors, runtime errors and misconfigurations of the policy.
    /// </para>
    /// <para>
    /// validationActions is declared as a set of action values. Order does not matter. validationActions may not contain duplicates of the same action.
    /// </para>
    /// <para>
    /// The supported actions values are:
    /// </para>
    /// <para>
    /// "Deny" specifies that a validation failure results in a denied request.
    /// </para>
    /// <para>
    /// "Warn" specifies that a validation failure is reported to the request client in HTTP Warning headers, with a warning code of 299. Warnings can be sent both for allowed or denied admission responses.
    /// </para>
    /// <para>
    /// "Audit" specifies that a validation failure is included in the published audit event for the request. The audit event will contain a <c>validation.policy.admission.k8s.io/validation_failure</c> audit annotation with a value containing the details of the validation failures, formatted as a JSON list of objects, each with the following fields: - message: The validation failure message string - policy: The resource name of the ValidatingAdmissionPolicy - binding: The resource name of the ValidatingAdmissionPolicyBinding - expressionIndex: The index of the failed validations in the ValidatingAdmissionPolicy - validationActions: The enforcement actions enacted for the validation failure Example audit annotation: <c>"validation.policy.admission.k8s.io/validation_failure": "[{\"message\": \"Invalid value\", {\"policy\": \"policy.example.com\", {\"binding\": \"policybinding.example.com\", {\"expressionIndex\": \"1\", {\"validationActions\": [\"Audit\"]}]"</c>
    /// </para>
    /// <para>
    /// Clients should expect to handle additional values by ignoring any values not recognized.
    /// </para>
    /// <para>
    /// "Deny" and "Warn" may not be used together since this combination needlessly duplicates the validation failure both in the API response body and the HTTP warning headers.
    /// </para>
    /// <para>
    /// Required.
    /// </para>
    /// </summary>
    [JsonPropertyName("validationActions")]
    public required IReadOnlyList<string> ValidationActions { get; init; }
}
