using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ResourceClaim references one entry in PodSpec.ResourceClaims.
/// </summary>
public record IoK8SApiCoreV1ResourceClaim
{
    /// <summary>
    /// Name must match the name of one entry in pod.spec.resourceClaims of the Pod where this field is used. It makes that resource available inside a container.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// Request is the name chosen for a request in the referenced claim. If empty, everything from the claim is made available, otherwise only the result of this request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("request")]
    public string? Request { get; init; }
}
