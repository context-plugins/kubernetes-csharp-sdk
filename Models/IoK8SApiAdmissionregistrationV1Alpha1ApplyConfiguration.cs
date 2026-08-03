using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ApplyConfiguration defines the desired configuration values of an object.
/// </summary>
public record IoK8SApiAdmissionregistrationV1Alpha1ApplyConfiguration
{
    /// <summary>
    /// expression will be evaluated by CEL to create an apply configuration. ref: https://github.com/google/cel-spec
    /// <para>
    /// Apply configurations are declared in CEL using object initialization. For example, this CEL expression returns an apply configuration to set a single field:
    /// </para>
    /// <para>
    /// 	Object{
    /// 	  spec: Object.spec{
    /// 	    serviceAccountName: "example"
    /// 	  }
    /// 	}
    /// </para>
    /// <para>
    /// Apply configurations may not modify atomic structs, maps or arrays due to the risk of accidental deletion of values not included in the apply configuration.
    /// </para>
    /// <para>
    /// CEL expressions have access to the object types needed to create apply configurations:
    /// </para>
    /// <list type="bullet">
    ///   <item><description>'Object' - CEL type of the resource object. - 'Object.&lt;fieldName&gt;' - CEL type of object field (such as 'Object.spec') - 'Object.&lt;fieldName1&gt;.&lt;fieldName2&gt;...&lt;fieldNameN&gt;` - CEL type of nested field (such as 'Object.spec.containers')</description></item>
    /// </list>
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
    /// The <c>apiVersion</c>, <c>kind</c>, <c>metadata.name</c> and <c>metadata.generateName</c> are always accessible from the root of the object. No other metadata properties are accessible.
    /// </para>
    /// <para>
    /// Only property names of the form <c>[a-zA-Z_.-/][a-zA-Z0-9_.-/]*</c> are accessible. Required.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expression")]
    public string? Expression { get; init; }
}
