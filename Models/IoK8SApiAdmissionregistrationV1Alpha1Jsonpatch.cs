using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// JSONPatch defines a JSON Patch.
/// </summary>
public record IoK8SApiAdmissionregistrationV1Alpha1Jsonpatch
{
    /// <summary>
    /// expression will be evaluated by CEL to create a <see href="https://jsonpatch.com/">JSON patch</see>. ref: https://github.com/google/cel-spec
    /// <para>
    /// expression must return an array of JSONPatch values.
    /// </para>
    /// <para>
    /// For example, this CEL expression returns a JSON patch to conditionally modify a value:
    /// </para>
    /// <para>
    /// 	  [
    /// 	    JSONPatch{op: "test", path: "/spec/example", value: "Red"},
    /// 	    JSONPatch{op: "replace", path: "/spec/example", value: "Green"}
    /// 	  ]
    /// </para>
    /// <para>
    /// To define an object for the patch value, use Object types. For example:
    /// </para>
    /// <para>
    /// 	  [
    /// 	    JSONPatch{
    /// 	      op: "add",
    /// 	      path: "/spec/selector",
    /// 	      value: Object.spec.selector{matchLabels: {"environment": "test"}}
    /// 	    }
    /// 	  ]
    /// </para>
    /// <para>
    /// To use strings containing '/' and '~' as JSONPatch path keys, use "jsonpatch.escapeKey". For example:
    /// </para>
    /// <para>
    /// 	  [
    /// 	    JSONPatch{
    /// 	      op: "add",
    /// 	      path: "/metadata/labels/" + jsonpatch.escapeKey("example.com/environment"),
    /// 	      value: "test"
    /// 	    },
    /// 	  ]
    /// </para>
    /// <para>
    /// CEL expressions have access to the types needed to create JSON patches and objects:
    /// </para>
    /// <para>
    /// - 'JSONPatch' - CEL type of JSON Patch operations. JSONPatch has the fields 'op', 'from', 'path' and 'value'.
    ///   See <see href="https://jsonpatch.com/">JSON patch</see> for more details. The 'value' field may be set to any of: string,
    ///   integer, array, map or object.  If set, the 'path' and 'from' fields must be set to a
    ///   <see href="https://datatracker.ietf.org/doc/html/rfc6901/">JSON pointer</see> string, where the 'jsonpatch.escapeKey()' CEL
    ///   function may be used to escape path keys containing '/' and '~'.
    /// - 'Object' - CEL type of the resource object. - 'Object.&lt;fieldName&gt;' - CEL type of object field (such as 'Object.spec') - 'Object.&lt;fieldName1&gt;.&lt;fieldName2&gt;...&lt;fieldNameN&gt;` - CEL type of nested field (such as 'Object.spec.containers')
    /// </para>
    /// <para>
    /// CEL expressions have access to the contents of the API request, organized into CEL variables as well as some other useful variables:
    /// </para>
    /// <para>
    /// - 'object' - The object from the incoming request. The value is null for DELETE requests. - 'oldObject' - The existing object. The value is null for CREATE requests. - 'request' - Attributes of the API request(<see href="/pkg/apis/admission/types.go#AdmissionRequest">ref</see>). - 'params' - Parameter resource referred to by the policy binding being evaluated. Only populated if the policy has a ParamKind. - 'namespaceObject' - The namespace object that the incoming object belongs to. The value is null for cluster-scoped resources. - 'variables' - Map of composited variables, from its name to its lazily evaluated value.
    ///   For example, a variable named 'foo' can be accessed as 'variables.foo'.
    /// - 'authorizer' - A CEL Authorizer. May be used to perform authorization checks for the principal (user or service account) of the request.
    ///   See https://pkg.go.dev/k8s.io/apiserver/pkg/cel/library#Authz
    /// - 'authorizer.requestResource' - A CEL ResourceCheck constructed from the 'authorizer' and configured with the
    ///   request resource.
    /// </para>
    /// <para>
    /// CEL expressions have access to <see href="https://kubernetes.io/docs/reference/using-api/cel/#cel-options-language-features-and-libraries">Kubernetes CEL function libraries</see> as well as:
    /// </para>
    /// <list type="bullet">
    ///   <item><description>'jsonpatch.escapeKey' - Performs JSONPatch key escaping. '~' and  '/' are escaped as '~0' and `~1' respectively).</description></item>
    /// </list>
    /// <para>
    /// Only property names of the form <c>[a-zA-Z_.-/][a-zA-Z0-9_.-/]*</c> are accessible. Required.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expression")]
    public string? Expression { get; init; }
}
