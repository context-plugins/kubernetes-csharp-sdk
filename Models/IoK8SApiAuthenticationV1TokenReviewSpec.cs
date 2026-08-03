using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// TokenReviewSpec is a description of the token authentication request.
/// </summary>
public record IoK8SApiAuthenticationV1TokenReviewSpec
{
    /// <summary>
    /// audiences is a list of the identifiers that the resource server presented with the token identifies as. Audience-aware token authenticators will verify that the token was intended for at least one of the audiences in this list. If no audiences are provided, the audience will default to the audience of the Kubernetes apiserver.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("audiences")]
    public IReadOnlyList<string>? Audiences { get; init; }

    /// <summary>
    /// token is the opaque bearer token.
    /// </summary>
    [JsonPropertyName("token")]
    public required string Token { get; init; }
}
