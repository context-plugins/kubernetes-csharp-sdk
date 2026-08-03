using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Subject matches the originator of a request, as identified by the request authentication system. There are three ways of matching an originator; by user, group, or service account.
/// </summary>
public record IoK8SApiFlowcontrolV1Subject
{
    /// <summary>
    /// GroupSubject holds detailed information for group-kind subject.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("group")]
    public IoK8SApiFlowcontrolV1GroupSubject? Group { get; init; }

    /// <summary>
    /// <c>kind</c> indicates which one of the other fields is non-empty. Required
    /// </summary>
    [JsonPropertyName("kind")]
    public required string Kind { get; init; }

    /// <summary>
    /// ServiceAccountSubject holds detailed information for service-account-kind subject.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceAccount")]
    public IoK8SApiFlowcontrolV1ServiceAccountSubject? ServiceAccount { get; init; }

    /// <summary>
    /// UserSubject holds detailed information for user-kind subject.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("user")]
    public IoK8SApiFlowcontrolV1UserSubject? User { get; init; }
}
