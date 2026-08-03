using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// WorkloadPodGroupResourceClaim references a dynamic resource claim that is shared across pods in the group.
/// </summary>
public record IoK8SApiSchedulingV1Alpha3WorkloadPodGroupResourceClaim
{
    /// <summary>
    /// name uniquely identifies this resource claim inside the group. This field is required. It must be a DNS_LABEL.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// resourceClaimName is the name of a ResourceClaim object in the same namespace. This field is optional. If it is not specified, no resource claim is used. If set, it must be a DNS subdomain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceClaimName")]
    public string? ResourceClaimName { get; init; }

    /// <summary>
    /// resourceClaimTemplateName is the name of a ResourceClaimTemplate object in the same namespace. This field is optional. If it is not specified, no resource claim template is used. If set, it must be a DNS subdomain.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceClaimTemplateName")]
    public string? ResourceClaimTemplateName { get; init; }
}
