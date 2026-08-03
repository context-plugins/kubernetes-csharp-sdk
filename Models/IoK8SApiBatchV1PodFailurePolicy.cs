using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PodFailurePolicy describes how failed pods influence the backoffLimit.
/// </summary>
public record IoK8SApiBatchV1PodFailurePolicy
{
    /// <summary>
    /// A list of pod failure policy rules. The rules are evaluated in order. Once a rule matches a Pod failure, the remaining of the rules are ignored. When no rule matches the Pod failure, the default handling applies - the counter of pod failures is incremented and it is checked against the backoffLimit. At most 20 elements are allowed.
    /// </summary>
    [JsonPropertyName("rules")]
    public required IReadOnlyList<IoK8SApiBatchV1PodFailurePolicyRule> Rules { get; init; }
}
