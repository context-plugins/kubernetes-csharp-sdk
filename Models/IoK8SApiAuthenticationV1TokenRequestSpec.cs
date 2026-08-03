using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// TokenRequestSpec contains client provided parameters of a token request.
/// </summary>
public record IoK8SApiAuthenticationV1TokenRequestSpec
{
    /// <summary>
    /// attestations is a map of well-known keys to string-slice values. The values for each key have a specific semantic meaning, which is documented on the key definition. Requesters of tokens may ask the Kubernetes API Server to attest to certain claims. The API Server may perform authorization checks depending on the key of this map.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("attestations")]
    public IReadOnlyDictionary<string, object>? Attestations { get; init; }

    /// <summary>
    /// audiences are the intendend audiences of the token. A recipient of a token must identify themself with an identifier in the list of audiences of the token, and otherwise should reject the token. A token issued for multiple audiences may be used to authenticate against any of the audiences listed but implies a high degree of trust between the target audiences.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("audiences")]
    public IReadOnlyList<string>? Audiences { get; init; }

    /// <summary>
    /// BoundObjectReference is a reference to an object that a token is bound to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("boundObjectRef")]
    public IoK8SApiAuthenticationV1BoundObjectReference? BoundObjectRef { get; init; }

    /// <summary>
    /// expirationSeconds is the requested duration of validity of the request. The token issuer may return a token with a different validity duration so a client needs to check the 'expiration' field in a response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expirationSeconds")]
    public long? ExpirationSeconds { get; init; }
}
