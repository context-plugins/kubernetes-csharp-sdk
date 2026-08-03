using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// SelfSubjectRulesReviewSpec defines the specification for SelfSubjectRulesReview.
/// </summary>
public record IoK8SApiAuthorizationV1SelfSubjectRulesReviewSpec
{
    /// <summary>
    /// namespace to evaluate rules for. Required.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("namespace")]
    public string? Namespace { get; init; }
}
