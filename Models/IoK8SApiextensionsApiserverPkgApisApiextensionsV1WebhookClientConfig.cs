using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// WebhookClientConfig contains the information to make a TLS connection with the webhook.
/// </summary>
public record IoK8SApiextensionsApiserverPkgApisApiextensionsV1WebhookClientConfig
{
    /// <summary>
    /// caBundle is a PEM encoded CA bundle which will be used to validate the webhook's server certificate. If unspecified, system trust roots on the apiserver are used.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("caBundle")]
    public string? CaBundle { get; init; }

    /// <summary>
    /// ServiceReference holds a reference to Service.legacy.k8s.io
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("service")]
    public IoK8SApiextensionsApiserverPkgApisApiextensionsV1ServiceReference? Service { get; init; }

    /// <summary>
    /// url gives the location of the webhook, in standard URL form (<c>scheme://host:port/path</c>). Exactly one of <c>url</c> or <c>service</c> must be specified.
    /// <para>
    /// The <c>host</c> should not refer to a service running in the cluster; use the <c>service</c> field instead. The host might be resolved via external DNS in some apiservers (e.g., <c>kube-apiserver</c> cannot resolve in-cluster DNS as that would be a layering violation). <c>host</c> may also be an IP address.
    /// </para>
    /// <para>
    /// Please note that using <c>localhost</c> or <c>127.0.0.1</c> as a <c>host</c> is risky unless you take great care to run this webhook on all hosts which run an apiserver which might need to make calls to this webhook. Such installs are likely to be non-portable, i.e., not easy to turn up in a new cluster.
    /// </para>
    /// <para>
    /// The scheme must be "https"; the URL must begin with "https://".
    /// </para>
    /// <para>
    /// A path is optional, and if present may be any string permissible in a URL. You may use the path to pass an arbitrary string to the webhook, for example, a cluster identifier.
    /// </para>
    /// <para>
    /// Attempting to use a user or basic auth e.g. "user:password@" is not allowed. Fragments ("#...") and query parameters ("?...") are not allowed, either.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("url")]
    public string? Url { get; init; }
}
