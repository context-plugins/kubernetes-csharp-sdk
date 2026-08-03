using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// MutatingAdmissionPolicySpec is the specification of the desired behavior of the admission policy.
/// </summary>
public record IoK8SApiAdmissionregistrationV1Alpha1MutatingAdmissionPolicySpec
{
    /// <summary>
    /// failurePolicy defines how to handle failures for the admission policy. Failures can occur from CEL expression parse errors, type check errors, runtime errors and invalid or mis-configured policy definitions or bindings.
    /// <para>
    /// A policy is invalid if paramKind refers to a non-existent Kind. A binding is invalid if paramRef.name refers to a non-existent resource.
    /// </para>
    /// <para>
    /// failurePolicy does not define how validations that evaluate to false are handled.
    /// </para>
    /// <para>
    /// Allowed values are Ignore or Fail. Defaults to Fail.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failurePolicy")]
    public string? FailurePolicy { get; init; }

    /// <summary>
    /// matchConditions is a list of conditions that must be met for a request to be validated. Match conditions filter requests that have already been matched by the matchConstraints. An empty list of matchConditions matches all requests. There are a maximum of 64 match conditions allowed.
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
    public IReadOnlyList<IoK8SApiAdmissionregistrationV1Alpha1MatchCondition>? MatchConditions { get; init; }

    /// <summary>
    /// MatchResources decides whether to run the admission control policy on an object based on whether it meets the match criteria. The exclude rules take precedence over include rules (if a resource matches both, it is excluded)
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchConstraints")]
    public IoK8SApiAdmissionregistrationV1Alpha1MatchResources? MatchConstraints { get; init; }

    /// <summary>
    /// mutations contain operations to perform on matching objects. mutations may not be empty; a minimum of one mutation is required. mutations are evaluated in order, and are reinvoked according to the reinvocationPolicy. The mutations of a policy are invoked for each binding of this policy and reinvocation of mutations occurs on a per binding basis.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mutations")]
    public IReadOnlyList<IoK8SApiAdmissionregistrationV1Alpha1Mutation>? Mutations { get; init; }

    /// <summary>
    /// ParamKind is a tuple of Group Kind and Version.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("paramKind")]
    public IoK8SApiAdmissionregistrationV1Alpha1ParamKind? ParamKind { get; init; }

    /// <summary>
    /// reinvocationPolicy indicates whether mutations may be called multiple times per MutatingAdmissionPolicyBinding as part of a single admission evaluation. Allowed values are "Never" and "IfNeeded".
    /// <para>
    /// Never: These mutations will not be called more than once per binding in a single admission evaluation.
    /// </para>
    /// <para>
    /// IfNeeded: These mutations may be invoked more than once per binding for a single admission request and there is no guarantee of order with respect to other admission plugins, admission webhooks, bindings of this policy and admission policies.  Mutations are only reinvoked when mutations change the object after this mutation is invoked. Required.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reinvocationPolicy")]
    public string? ReinvocationPolicy { get; init; }

    /// <summary>
    /// variables contain definitions of variables that can be used in composition of other expressions. Each variable is defined as a named CEL expression. The variables defined here will be available under <c>variables</c> in other expressions of the policy except matchConditions because matchConditions are evaluated before the rest of the policy.
    /// <para>
    /// The expression of a variable can refer to other variables defined earlier in the list but not those after. Thus, variables must be sorted by the order of first appearance and acyclic.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("variables")]
    public IReadOnlyList<IoK8SApiAdmissionregistrationV1Alpha1Variable>? Variables { get; init; }
}
