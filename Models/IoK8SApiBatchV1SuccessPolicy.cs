using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// SuccessPolicy describes when a Job can be declared as succeeded based on the success of some indexes.
/// </summary>
public record IoK8SApiBatchV1SuccessPolicy
{
    /// <summary>
    /// rules represents the list of alternative rules for the declaring the Jobs as successful before <c>.status.succeeded &gt;= .spec.completions</c>. Once any of the rules are met, the "SuccessCriteriaMet" condition is added, and the lingering pods are removed. The terminal state for such a Job has the "Complete" condition. Additionally, these rules are evaluated in order; Once the Job meets one of the rules, other rules are ignored. At most 20 elements are allowed.
    /// </summary>
    [JsonPropertyName("rules")]
    public required IReadOnlyList<IoK8SApiBatchV1SuccessPolicyRule> Rules { get; init; }
}
