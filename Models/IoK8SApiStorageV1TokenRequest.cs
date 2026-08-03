using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// TokenRequest contains parameters of a service account token.
/// </summary>
public record IoK8SApiStorageV1TokenRequest
{
    /// <summary>
    /// audience is the intended audience of the token in "TokenRequestSpec". It will default to the audiences of kube apiserver.
    /// </summary>
    [JsonPropertyName("audience")]
    public required string Audience { get; init; }

    /// <summary>
    /// expirationSeconds is the duration of validity of the token in "TokenRequestSpec". It has the same default value of "ExpirationSeconds" in "TokenRequestSpec".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expirationSeconds")]
    public long? ExpirationSeconds { get; init; }
}
