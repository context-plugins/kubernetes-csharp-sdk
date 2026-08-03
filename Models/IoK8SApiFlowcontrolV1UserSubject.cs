using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// UserSubject holds detailed information for user-kind subject.
/// </summary>
public record IoK8SApiFlowcontrolV1UserSubject
{
    /// <summary>
    /// <c>name</c> is the username that matches, or "*" to match all usernames. Required.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }
}
