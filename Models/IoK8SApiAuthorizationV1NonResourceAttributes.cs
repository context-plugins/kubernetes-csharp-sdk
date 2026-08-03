using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// NonResourceAttributes includes the authorization attributes available for non-resource requests to the Authorizer interface
/// </summary>
public record IoK8SApiAuthorizationV1NonResourceAttributes
{
    /// <summary>
    /// path is the URL path of the request
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("path")]
    public string? Path { get; init; }

    /// <summary>
    /// verb is the standard HTTP verb
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("verb")]
    public string? Verb { get; init; }
}
