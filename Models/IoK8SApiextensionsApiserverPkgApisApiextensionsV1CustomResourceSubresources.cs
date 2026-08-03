using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// CustomResourceSubresources defines the status and scale subresources for CustomResources.
/// </summary>
public record IoK8SApiextensionsApiserverPkgApisApiextensionsV1CustomResourceSubresources
{
    /// <summary>
    /// CustomResourceSubresourceScale defines how to serve the scale subresource for CustomResources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scale")]
    public IoK8SApiextensionsApiserverPkgApisApiextensionsV1CustomResourceSubresourceScale? Scale { get; init; }

    /// <summary>
    /// CustomResourceSubresourceStatus defines how to serve the status subresource for CustomResources. Status is represented by the <c>.status</c> JSON path inside of a CustomResource. When set, * exposes a /status subresource for the custom resource * PUT requests to the /status subresource take a custom resource object, and ignore changes to anything except the status stanza * PUT/POST/PATCH requests to the custom resource ignore changes to the status stanza
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public object? Status { get; init; }
}
