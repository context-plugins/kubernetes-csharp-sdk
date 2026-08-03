using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ExpressionWarning is a warning information that targets a specific expression.
/// </summary>
public record IoK8SApiAdmissionregistrationV1ExpressionWarning
{
    /// <summary>
    /// fieldRef is the path to the field that refers to the expression. For example, the reference to the expression of the first item of validations is "spec.validations[0].expression"
    /// </summary>
    [JsonPropertyName("fieldRef")]
    public required string FieldRef { get; init; }

    /// <summary>
    /// warning contains the content of type checking information in a human-readable form. Each line of the warning contains the type that the expression is checked against, followed by the type check error from the compiler.
    /// </summary>
    [JsonPropertyName("warning")]
    public required string Warning { get; init; }
}
