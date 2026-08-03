using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// CustomResourceSubresourceScale defines how to serve the scale subresource for CustomResources.
/// </summary>
public record IoK8SApiextensionsApiserverPkgApisApiextensionsV1CustomResourceSubresourceScale
{
    /// <summary>
    /// labelSelectorPath defines the JSON path inside of a custom resource that corresponds to Scale <c>status.selector</c>. Only JSON paths without the array notation are allowed. Must be a JSON Path under <c>.status</c> or <c>.spec</c>. Must be set to work with HorizontalPodAutoscaler. The field pointed by this JSON path must be a string field (not a complex selector struct) which contains a serialized label selector in string form. More info: https://kubernetes.io/docs/tasks/access-kubernetes-api/custom-resources/custom-resource-definitions#scale-subresource If there is no value under the given path in the custom resource, the <c>status.selector</c> value in the <c>/scale</c> subresource will default to the empty string.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("labelSelectorPath")]
    public string? LabelSelectorPath { get; init; }

    /// <summary>
    /// specReplicasPath defines the JSON path inside of a custom resource that corresponds to Scale <c>spec.replicas</c>. Only JSON paths without the array notation are allowed. Must be a JSON Path under <c>.spec</c>. If there is no value under the given path in the custom resource, the <c>/scale</c> subresource will return an error on GET.
    /// </summary>
    [JsonPropertyName("specReplicasPath")]
    public required string SpecReplicasPath { get; init; }

    /// <summary>
    /// statusReplicasPath defines the JSON path inside of a custom resource that corresponds to Scale <c>status.replicas</c>. Only JSON paths without the array notation are allowed. Must be a JSON Path under <c>.status</c>. If there is no value under the given path in the custom resource, the <c>status.replicas</c> value in the <c>/scale</c> subresource will default to 0.
    /// </summary>
    [JsonPropertyName("statusReplicasPath")]
    public required string StatusReplicasPath { get; init; }
}
