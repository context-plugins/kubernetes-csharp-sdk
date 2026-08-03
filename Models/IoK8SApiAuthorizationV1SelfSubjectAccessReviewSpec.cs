using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// SelfSubjectAccessReviewSpec is a description of the access request.  Exactly one of resourceAttributes and nonResourceAttributes must be set
/// </summary>
public record IoK8SApiAuthorizationV1SelfSubjectAccessReviewSpec
{
    /// <summary>
    /// NonResourceAttributes includes the authorization attributes available for non-resource requests to the Authorizer interface
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nonResourceAttributes")]
    public IoK8SApiAuthorizationV1NonResourceAttributes? NonResourceAttributes { get; init; }

    /// <summary>
    /// ResourceAttributes includes the authorization attributes available for resource requests to the Authorizer interface
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceAttributes")]
    public IoK8SApiAuthorizationV1ResourceAttributes? ResourceAttributes { get; init; }
}
