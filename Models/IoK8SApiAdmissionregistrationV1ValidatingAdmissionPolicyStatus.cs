using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ValidatingAdmissionPolicyStatus represents the status of an admission validation policy.
/// </summary>
public record IoK8SApiAdmissionregistrationV1ValidatingAdmissionPolicyStatus
{
    /// <summary>
    /// conditions represent the latest available observations of a policy's current state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditions")]
    public IReadOnlyList<IoK8SApimachineryPkgApisMetaV1Condition>? Conditions { get; init; }

    /// <summary>
    /// observedGeneration is the generation observed by the controller.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("observedGeneration")]
    public long? ObservedGeneration { get; init; }

    /// <summary>
    /// TypeChecking contains results of type checking the expressions in the ValidatingAdmissionPolicy
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("typeChecking")]
    public IoK8SApiAdmissionregistrationV1TypeChecking? TypeChecking { get; init; }
}
