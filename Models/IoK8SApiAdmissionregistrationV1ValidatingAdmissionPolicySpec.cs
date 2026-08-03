using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ValidatingAdmissionPolicySpec is the specification of the desired behavior of the AdmissionPolicy.
/// </summary>
public record IoK8SApiAdmissionregistrationV1ValidatingAdmissionPolicySpec
{
    /// <summary>
    /// auditAnnotations contains CEL expressions which are used to produce audit annotations for the audit event of the API request. validations and auditAnnotations may not both be empty; a least one of validations or auditAnnotations is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("auditAnnotations")]
    public IReadOnlyList<IoK8SApiAdmissionregistrationV1AuditAnnotation>? AuditAnnotations { get; init; }

    /// <summary>
    /// failurePolicy defines how to handle failures for the admission policy. Failures can occur from CEL expression parse errors, type check errors, runtime errors and invalid or mis-configured policy definitions or bindings.
    /// <para>
    /// A policy is invalid if spec.paramKind refers to a non-existent Kind. A binding is invalid if spec.paramRef.name refers to a non-existent resource.
    /// </para>
    /// <para>
    /// failurePolicy does not define how validations that evaluate to false are handled.
    /// </para>
    /// <para>
    /// When failurePolicy is set to Fail, ValidatingAdmissionPolicyBinding validationActions define how failures are enforced.
    /// </para>
    /// <para>
    /// Allowed values are Ignore or Fail. Defaults to Fail.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failurePolicy")]
    public string? FailurePolicy { get; init; }

    /// <summary>
    /// matchConditions is a list of conditions that must be met for a request to be validated. Match conditions filter requests that have already been matched by the rules, namespaceSelector, and objectSelector. An empty list of matchConditions matches all requests. There are a maximum of 64 match conditions allowed.
    /// <para>
    /// If a parameter object is provided, it can be accessed via the <c>params</c> handle in the same manner as validation expressions.
    /// </para>
    /// <para>
    /// The exact matching logic is (in order):
    ///   1. If ANY matchCondition evaluates to FALSE, the policy is skipped.
    ///   2. If ALL matchConditions evaluate to TRUE, the policy is evaluated.
    ///   3. If any matchCondition evaluates to an error (but none are FALSE):
    ///      - If failurePolicy=Fail, reject the request
    ///      - If failurePolicy=Ignore, the policy is skipped
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchConditions")]
    public IReadOnlyList<IoK8SApiAdmissionregistrationV1MatchCondition>? MatchConditions { get; init; }

    /// <summary>
    /// MatchResources decides whether to run the admission control policy on an object based on whether it meets the match criteria. The exclude rules take precedence over include rules (if a resource matches both, it is excluded)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchConstraints")]
    public IoK8SApiAdmissionregistrationV1MatchResources? MatchConstraints { get; init; }

    /// <summary>
    /// ParamKind is a tuple of Group Kind and Version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paramKind")]
    public IoK8SApiAdmissionregistrationV1ParamKind? ParamKind { get; init; }

    /// <summary>
    /// validations contain CEL expressions which is used to apply the validation. Validations and AuditAnnotations may not both be empty; a minimum of one Validations or AuditAnnotations is required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("validations")]
    public IReadOnlyList<IoK8SApiAdmissionregistrationV1Validation>? Validations { get; init; }

    /// <summary>
    /// variables contain definitions of variables that can be used in composition of other expressions. Each variable is defined as a named CEL expression. The variables defined here will be available under <c>variables</c> in other expressions of the policy except MatchConditions because MatchConditions are evaluated before the rest of the policy.
    /// <para>
    /// The expression of a variable can refer to other variables defined earlier in the list but not those after. Thus, Variables must be sorted by the order of first appearance and acyclic.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("variables")]
    public IReadOnlyList<IoK8SApiAdmissionregistrationV1Variable>? Variables { get; init; }
}
