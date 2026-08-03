using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// GroupSubject holds detailed information for group-kind subject.
/// </summary>
public record IoK8SApiFlowcontrolV1GroupSubject
{
    /// <summary>
    /// name is the user group that matches, or "*" to match all user groups. See https://github.com/kubernetes/apiserver/blob/master/pkg/authentication/user/user.go for some well-known group names. Required.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }
}
