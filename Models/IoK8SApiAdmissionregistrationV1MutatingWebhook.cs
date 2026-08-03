using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// MutatingWebhook describes an admission webhook and the resources and operations it applies to.
/// </summary>
public record IoK8SApiAdmissionregistrationV1MutatingWebhook
{
    /// <summary>
    /// admissionReviewVersions is an ordered list of preferred <c>AdmissionReview</c> versions the Webhook expects. API server will try to use first version in the list which it supports. If none of the versions specified in this list supported by API server, validation will fail for this object. If a persisted webhook configuration specifies allowed versions and does not include any versions known to the API Server, calls to the webhook will fail and be subject to the failure policy.
    /// </summary>
    [JsonPropertyName("admissionReviewVersions")]
    public required IReadOnlyList<string> AdmissionReviewVersions { get; init; }

    /// <summary>
    /// WebhookClientConfig contains the information to make a TLS connection with the webhook
    /// </summary>
    [JsonPropertyName("clientConfig")]
    public required IoK8SApiAdmissionregistrationV1WebhookClientConfig ClientConfig { get; init; }

    /// <summary>
    /// failurePolicy defines how unrecognized errors from the admission endpoint are handled - allowed values are Ignore or Fail. Defaults to Fail.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("failurePolicy")]
    public string? FailurePolicy { get; init; }

    /// <summary>
    /// matchConditions is a list of conditions that must be met for a request to be sent to this webhook. Match conditions filter requests that have already been matched by the rules, namespaceSelector, and objectSelector. An empty list of matchConditions matches all requests. There are a maximum of 64 match conditions allowed.
    /// <para>
    /// The exact matching logic is (in order):
    ///   1. If ANY matchCondition evaluates to FALSE, the webhook is skipped.
    ///   2. If ALL matchConditions evaluate to TRUE, the webhook is called.
    ///   3. If any matchCondition evaluates to an error (but none are FALSE):
    ///      - If failurePolicy=Fail, reject the request
    ///      - If failurePolicy=Ignore, the error is ignored and the webhook is skipped
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchConditions")]
    public IReadOnlyList<IoK8SApiAdmissionregistrationV1MatchCondition>? MatchConditions { get; init; }

    /// <summary>
    /// matchPolicy defines how the "rules" list is used to match incoming requests. Allowed values are "Exact" or "Equivalent".
    /// <list type="bullet">
    ///   <item><description>Exact: match a request only if it exactly matches a specified rule. For example, if deployments can be modified via apps/v1, apps/v1beta1, and extensions/v1beta1, but "rules" only included <c>apiGroups:["apps"], apiVersions:["v1"], resources: ["deployments"]</c>, a request to apps/v1beta1 or extensions/v1beta1 would not be sent to the webhook.</description></item>
    /// </list>
    /// <list type="bullet">
    ///   <item><description>Equivalent: match a request if modifies a resource listed in rules, even via another API group or version. For example, if deployments can be modified via apps/v1, apps/v1beta1, and extensions/v1beta1, and "rules" only included <c>apiGroups:["apps"], apiVersions:["v1"], resources: ["deployments"]</c>, a request to apps/v1beta1 or extensions/v1beta1 would be converted to apps/v1 and sent to the webhook.</description></item>
    /// </list>
    /// <para>
    /// Defaults to "Equivalent"
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("matchPolicy")]
    public string? MatchPolicy { get; init; }

    /// <summary>
    /// name is the name of the admission webhook. Name should be fully qualified, e.g., imagepolicy.kubernetes.io, where "imagepolicy" is the name of the webhook, and kubernetes.io is the name of the organization. Required.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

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
    /// reinvocationPolicy indicates whether this webhook should be called multiple times as part of a single admission evaluation. Allowed values are "Never" and "IfNeeded".
    /// <para>
    /// Never: the webhook will not be called more than once in a single admission evaluation.
    /// </para>
    /// <para>
    /// IfNeeded: the webhook will be called at least one additional time as part of the admission evaluation if the object being admitted is modified by other admission plugins after the initial webhook call. Webhooks that specify this option *must* be idempotent, able to process objects they previously admitted. Note: * the number of additional invocations is not guaranteed to be exactly one. * if additional invocations result in further modifications to the object, webhooks are not guaranteed to be invoked again. * webhooks that use this option may be reordered to minimize the number of additional invocations. * to validate an object after all mutations are guaranteed complete, use a validating admission webhook instead.
    /// </para>
    /// <para>
    /// Defaults to "Never".
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reinvocationPolicy")]
    public string? ReinvocationPolicy { get; init; }

    /// <summary>
    /// rules describes what operations on what resources/subresources the webhook cares about. The webhook cares about an operation if it matches _any_ Rule. However, in order to prevent ValidatingAdmissionWebhooks and MutatingAdmissionWebhooks from putting the cluster in a state which cannot be recovered from without completely disabling the plugin, ValidatingAdmissionWebhooks and MutatingAdmissionWebhooks are never called on admission requests for ValidatingWebhookConfiguration and MutatingWebhookConfiguration objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rules")]
    public IReadOnlyList<IoK8SApiAdmissionregistrationV1RuleWithOperations>? Rules { get; init; }

    /// <summary>
    /// sideEffects states whether this webhook has side effects. Acceptable values are: None, NoneOnDryRun (webhooks created via v1beta1 may also specify Some or Unknown). Webhooks with side effects MUST implement a reconciliation system, since a request may be rejected by a future step in the admission chain and the side effects therefore need to be undone. Requests with the dryRun attribute will be auto-rejected if they match a webhook with sideEffects == Unknown or Some.
    /// </summary>
    [JsonPropertyName("sideEffects")]
    public required string SideEffects { get; init; }

    /// <summary>
    /// timeoutSeconds specifies the timeout for this webhook. After the timeout passes, the webhook call will be ignored or the API call will fail based on the failure policy. The timeout value must be between 1 and 30 seconds. Default to 10 seconds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timeoutSeconds")]
    public int? TimeoutSeconds { get; init; }
}
