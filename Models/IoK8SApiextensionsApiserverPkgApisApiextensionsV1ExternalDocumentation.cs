using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ExternalDocumentation allows referencing an external resource for extended documentation.
/// </summary>
public record IoK8SApiextensionsApiserverPkgApisApiextensionsV1ExternalDocumentation
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("url")]
    public string? Url { get; init; }
}
