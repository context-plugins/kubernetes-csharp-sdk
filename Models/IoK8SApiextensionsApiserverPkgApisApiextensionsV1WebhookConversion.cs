using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// WebhookConversion describes how to call a conversion webhook
/// </summary>
public record IoK8SApiextensionsApiserverPkgApisApiextensionsV1WebhookConversion
{
    /// <summary>
    /// WebhookClientConfig contains the information to make a TLS connection with the webhook.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientConfig")]
    public IoK8SApiextensionsApiserverPkgApisApiextensionsV1WebhookClientConfig? ClientConfig { get; init; }

    /// <summary>
    /// conversionReviewVersions is an ordered list of preferred <c>ConversionReview</c> versions the Webhook expects. The API server will use the first version in the list which it supports. If none of the versions specified in this list are supported by API server, conversion will fail for the custom resource. If a persisted Webhook configuration specifies allowed versions and does not include any versions known to the API Server, calls to the webhook will fail.
    /// </summary>
    [JsonPropertyName("conversionReviewVersions")]
    public required IReadOnlyList<string> ConversionReviewVersions { get; init; }
}
