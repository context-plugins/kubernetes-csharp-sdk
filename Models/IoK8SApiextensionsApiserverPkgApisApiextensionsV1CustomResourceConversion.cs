using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// CustomResourceConversion describes how to convert different versions of a CR.
/// </summary>
public record IoK8SApiextensionsApiserverPkgApisApiextensionsV1CustomResourceConversion
{
    /// <summary>
    /// strategy specifies how custom resources are converted between versions. Allowed values are: - <c>"None"</c>: The converter only change the apiVersion and would not touch any other field in the custom resource. - <c>"Webhook"</c>: API Server will call to an external webhook to do the conversion. Additional information
    ///   is needed for this option. This requires spec.preserveUnknownFields to be false, and spec.conversion.webhook to be set.
    /// </summary>
    [JsonPropertyName("strategy")]
    public required string Strategy { get; init; }

    /// <summary>
    /// WebhookConversion describes how to call a conversion webhook
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("webhook")]
    public IoK8SApiextensionsApiserverPkgApisApiextensionsV1WebhookConversion? Webhook { get; init; }
}
