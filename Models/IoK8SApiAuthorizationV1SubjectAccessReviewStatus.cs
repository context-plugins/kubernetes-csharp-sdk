using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// SubjectAccessReviewStatus
/// </summary>
public record IoK8SApiAuthorizationV1SubjectAccessReviewStatus
{
    /// <summary>
    /// allowed is required. True if the action would be allowed, false otherwise.
    /// </summary>
    [JsonPropertyName("allowed")]
    public required bool Allowed { get; init; }

    /// <summary>
    /// denied is optional. True if the action would be denied, otherwise false. If both allowed is false and denied is false, then the authorizer has no opinion on whether to authorize the action. Denied may not be true if Allowed is true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("denied")]
    public bool? Denied { get; init; }

    /// <summary>
    /// evaluationError is an indication that some error occurred during the authorization check. It is entirely possible to get an error and be able to continue determine authorization status in spite of it. For instance, RBAC can be missing a role, but enough roles are still present and bound to reason about the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("evaluationError")]
    public string? EvaluationError { get; init; }

    /// <summary>
    /// reason is optional.  It indicates why a request was allowed or denied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("reason")]
    public string? Reason { get; init; }
}
