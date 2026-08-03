using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Variable is the definition of a variable that is used for composition. A variable is defined as a named expression.
/// </summary>
public record IoK8SApiAdmissionregistrationV1Beta1Variable
{
    /// <summary>
    /// expression is the expression that will be evaluated as the value of the variable. The CEL expression has access to the same identifiers as the CEL expressions in Validation.
    /// </summary>
    [JsonPropertyName("expression")]
    public required string Expression { get; init; }

    /// <summary>
    /// name is the name of the variable. The name must be a valid CEL identifier and unique among all variables. The variable can be accessed in other expressions through <c>variables</c> For example, if name is "foo", the variable will be available as <c>variables.foo</c>
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }
}
