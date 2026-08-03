using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ParamRef describes how to locate the params to be used as input to expressions of rules applied by a policy binding.
/// </summary>
public record IoK8SApiAdmissionregistrationV1Beta1ParamRef
{
    /// <summary>
    /// name is the name of the resource being referenced.
    /// <para>
    /// One of <c>name</c> or <c>selector</c> must be set, but <c>name</c> and <c>selector</c> are mutually exclusive properties. If one is set, the other must be unset.
    /// </para>
    /// <para>
    /// A single parameter used for all admission requests can be configured by setting the <c>name</c> field, leaving <c>selector</c> blank, and setting namespace if <c>paramKind</c> is namespace-scoped.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// namespace is the namespace of the referenced resource. Allows limiting the search for params to a specific namespace. Applies to both <c>name</c> and <c>selector</c> fields.
    /// <para>
    /// A per-namespace parameter may be used by specifying a namespace-scoped <c>paramKind</c> in the policy and leaving this field empty.
    /// </para>
    /// <list type="bullet">
    ///   <item><description>If <c>paramKind</c> is cluster-scoped, this field MUST be unset. Setting this field results in a configuration error.</description></item>
    /// </list>
    /// <list type="bullet">
    ///   <item><description>If <c>paramKind</c> is namespace-scoped, the namespace of the object being evaluated for admission will be used when this field is left unset. Take care that if this is left empty the binding must not match any cluster-scoped resources, which will result in an error.</description></item>
    /// </list>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespace")]
    public string? Namespace { get; init; }

    /// <summary>
    /// parameterNotFoundAction controls the behavior of the binding when the resource exists, and name or selector is valid, but there are no parameters matched by the binding. If the value is set to <c>Allow</c>, then no matched parameters will be treated as successful validation by the binding. If set to <c>Deny</c>, then no matched parameters will be subject to the <c>failurePolicy</c> of the policy.
    /// <para>
    /// Allowed values are <c>Allow</c> or <c>Deny</c>
    /// </para>
    /// <para>
    /// Required
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("parameterNotFoundAction")]
    public string? ParameterNotFoundAction { get; init; }

    /// <summary>
    /// A label selector is a label query over a set of resources. The result of matchLabels and matchExpressions are ANDed. An empty label selector matches all objects. A null label selector matches no objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("selector")]
    public IoK8SApimachineryPkgApisMetaV1LabelSelector? Selector { get; init; }
}
