using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ISCSIPersistentVolumeSource represents an ISCSI disk. ISCSI volumes can only be mounted as read/write once. ISCSI volumes support ownership management and SELinux relabeling.
/// </summary>
public record IoK8SApiCoreV1IscsipersistentVolumeSource
{
    /// <summary>
    /// chapAuthDiscovery defines whether support iSCSI Discovery CHAP authentication
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("chapAuthDiscovery")]
    public bool? ChapAuthDiscovery { get; init; }

    /// <summary>
    /// chapAuthSession defines whether support iSCSI Session CHAP authentication
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("chapAuthSession")]
    public bool? ChapAuthSession { get; init; }

    /// <summary>
    /// fsType is the filesystem type of the volume that you want to mount. Tip: Ensure that the filesystem type is supported by the host operating system. Examples: "ext4", "xfs", "ntfs". Implicitly inferred to be "ext4" if unspecified. More info: https://kubernetes.io/docs/concepts/storage/volumes#iscsi
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fsType")]
    public string? FsType { get; init; }

    /// <summary>
    /// initiatorName is the custom iSCSI Initiator Name. If initiatorName is specified with iscsiInterface simultaneously, new iSCSI interface &lt;target portal&gt;:&lt;volume name&gt; will be created for the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("initiatorName")]
    public string? InitiatorName { get; init; }

    /// <summary>
    /// iqn is Target iSCSI Qualified Name.
    /// </summary>
    [JsonPropertyName("iqn")]
    public required string Iqn { get; init; }

    /// <summary>
    /// iscsiInterface is the interface Name that uses an iSCSI transport. Defaults to 'default' (tcp).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iscsiInterface")]
    public string? IscsiInterface { get; init; }

    /// <summary>
    /// lun is iSCSI Target Lun number.
    /// </summary>
    [JsonPropertyName("lun")]
    public required int Lun { get; init; }

    /// <summary>
    /// portals is the iSCSI Target Portal List. The Portal is either an IP or ip_addr:port if the port is other than default (typically TCP ports 860 and 3260).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("portals")]
    public IReadOnlyList<string>? Portals { get; init; }

    /// <summary>
    /// readOnly here will force the ReadOnly setting in VolumeMounts. Defaults to false.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("readOnly")]
    public bool? ReadOnly { get; init; }

    /// <summary>
    /// SecretReference represents a Secret Reference. It has enough information to retrieve secret in any namespace
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secretRef")]
    public IoK8SApiCoreV1SecretReference? SecretRef { get; init; }

    /// <summary>
    /// targetPortal is iSCSI Target Portal. The Portal is either an IP or ip_addr:port if the port is other than default (typically TCP ports 860 and 3260).
    /// </summary>
    [JsonPropertyName("targetPortal")]
    public required string TargetPortal { get; init; }
}
