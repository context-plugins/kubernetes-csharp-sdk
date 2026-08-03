using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// SelfSubjectReviewStatus is filled by the kube-apiserver and sent back to a user.
/// </summary>
public record IoK8SApiAuthenticationV1SelfSubjectReviewStatus
{
    /// <summary>
    /// UserInfo holds the information about the user needed to implement the user.Info interface.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("userInfo")]
    public IoK8SApiAuthenticationV1UserInfo? UserInfo { get; init; }
}
