using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// WindowsSecurityContextOptions contain Windows-specific options and credentials.
/// </summary>
public record IoK8SApiCoreV1WindowsSecurityContextOptions
{
    /// <summary>
    /// GMSACredentialSpec is where the GMSA admission webhook (https://github.com/kubernetes-sigs/windows-gmsa) inlines the contents of the GMSA credential spec named by the GMSACredentialSpecName field.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gmsaCredentialSpec")]
    public string? GmsaCredentialSpec { get; init; }

    /// <summary>
    /// GMSACredentialSpecName is the name of the GMSA credential spec to use.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gmsaCredentialSpecName")]
    public string? GmsaCredentialSpecName { get; init; }

    /// <summary>
    /// HostProcess determines if a container should be run as a 'Host Process' container. All of a Pod's containers must have the same effective HostProcess value (it is not allowed to have a mix of HostProcess containers and non-HostProcess containers). In addition, if HostProcess is true then HostNetwork must also be set to true.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hostProcess")]
    public bool? HostProcess { get; init; }

    /// <summary>
    /// The UserName in Windows to run the entrypoint of the container process. Defaults to the user specified in image metadata if unspecified. May also be set in PodSecurityContext. If set in both SecurityContext and PodSecurityContext, the value specified in SecurityContext takes precedence.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("runAsUserName")]
    public string? RunAsUserName { get; init; }
}
