using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// TypeChecking contains results of type checking the expressions in the ValidatingAdmissionPolicy
/// </summary>
public record IoK8SApiAdmissionregistrationV1TypeChecking
{
    /// <summary>
    /// expressionWarnings contains the type checking warnings for each expression.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expressionWarnings")]
    public IReadOnlyList<IoK8SApiAdmissionregistrationV1ExpressionWarning>? ExpressionWarnings { get; init; }
}
