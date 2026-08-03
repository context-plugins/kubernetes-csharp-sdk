using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// APIServiceStatus contains derived information about an API server
/// </summary>
public record IoK8SKubeAggregatorPkgApisApiregistrationV1ApiserviceStatus
{
    /// <summary>
    /// Current service state of apiService.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditions")]
    public IReadOnlyList<IoK8SKubeAggregatorPkgApisApiregistrationV1ApiserviceCondition>? Conditions { get; init; }
}
