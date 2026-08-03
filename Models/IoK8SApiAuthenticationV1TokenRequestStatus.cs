using System;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// TokenRequestStatus is the result of a token request.
/// </summary>
public record IoK8SApiAuthenticationV1TokenRequestStatus
{
    /// <summary>
    /// Time is a wrapper around time.Time which supports correct marshaling to YAML and JSON.  Wrappers are provided for many of the factory methods that the time package offers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("expirationTimestamp")]
    public DateTimeOffset? ExpirationTimestamp { get; init; }

    /// <summary>
    /// token is the opaque bearer token.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("token")]
    public string? Token { get; init; }
}
