using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// AppArmorProfile defines a pod or container's AppArmor settings.
/// </summary>
public record IoK8SApiCoreV1AppArmorProfile
{
    /// <summary>
    /// localhostProfile indicates a profile loaded on the node that should be used. The profile must be preconfigured on the node to work. Must match the loaded name of the profile. Must be set if and only if type is "Localhost".
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("localhostProfile")]
    public string? LocalhostProfile { get; init; }

    /// <summary>
    /// type indicates which kind of AppArmor profile will be applied. Valid options are:
    ///   Localhost - a profile pre-loaded on the node.
    ///   RuntimeDefault - the container runtime's default profile.
    ///   Unconfined - no AppArmor enforcement.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; init; }
}
