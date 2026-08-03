using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// HTTPIngressRuleValue is a list of http selectors pointing to backends. In the example: http://&lt;host&gt;/&lt;path&gt;?&lt;searchpart&gt; -&gt; backend where where parts of the url correspond to RFC 3986, this resource will be used to match against everything after the last '/' and before the first '?' or '#'.
/// </summary>
public record IoK8SApiNetworkingV1HttpingressRuleValue
{
    /// <summary>
    /// paths is a collection of paths that map requests to backends.
    /// </summary>
    [JsonPropertyName("paths")]
    public required IReadOnlyList<IoK8SApiNetworkingV1HttpingressPath> Paths { get; init; }
}
