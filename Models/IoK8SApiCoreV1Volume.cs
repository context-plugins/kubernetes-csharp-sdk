using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Volume represents a named volume in a pod that may be accessed by any container in the pod.
/// </summary>
public record IoK8SApiCoreV1Volume
{
    /// <summary>
    /// Represents a Persistent Disk resource in AWS.
    /// <para>
    /// An AWS EBS disk must exist before mounting to a container. The disk must also be in the same AWS zone as the kubelet. An AWS EBS disk can only be mounted as read/write once. AWS EBS volumes support ownership management and SELinux relabeling.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("awsElasticBlockStore")]
    public IoK8SApiCoreV1AwselasticBlockStoreVolumeSource? AwsElasticBlockStore { get; init; }

    /// <summary>
    /// AzureDisk represents an Azure Data Disk mount on the host and bind mount to the pod.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("azureDisk")]
    public IoK8SApiCoreV1AzureDiskVolumeSource? AzureDisk { get; init; }

    /// <summary>
    /// AzureFile represents an Azure File Service mount on the host and bind mount to the pod.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("azureFile")]
    public IoK8SApiCoreV1AzureFileVolumeSource? AzureFile { get; init; }

    /// <summary>
    /// Represents a Ceph Filesystem mount that lasts the lifetime of a pod Cephfs volumes do not support ownership management or SELinux relabeling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cephfs")]
    public IoK8SApiCoreV1CephFsvolumeSource? Cephfs { get; init; }

    /// <summary>
    /// Represents a cinder volume resource in Openstack. A Cinder volume must exist before mounting to a container. The volume must also be in the same region as the kubelet. Cinder volumes support ownership management and SELinux relabeling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cinder")]
    public IoK8SApiCoreV1CinderVolumeSource? Cinder { get; init; }

    /// <summary>
    /// Adapts a ConfigMap into a volume.
    /// <para>
    /// The contents of the target ConfigMap's Data field will be presented in a volume as files using the keys in the Data field as the file names, unless the items element is populated with specific mappings of keys to paths. ConfigMap volumes support ownership management and SELinux relabeling.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("configMap")]
    public IoK8SApiCoreV1ConfigMapVolumeSource? ConfigMap { get; init; }

    /// <summary>
    /// Represents a source location of a volume to mount, managed by an external CSI driver
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("csi")]
    public IoK8SApiCoreV1CsivolumeSource? Csi { get; init; }

    /// <summary>
    /// DownwardAPIVolumeSource represents a volume containing downward API info. Downward API volumes support ownership management and SELinux relabeling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("downwardAPI")]
    public IoK8SApiCoreV1DownwardApivolumeSource? DownwardApi { get; init; }

    /// <summary>
    /// Represents an empty directory for a pod. Empty directory volumes support ownership management and SELinux relabeling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("emptyDir")]
    public IoK8SApiCoreV1EmptyDirVolumeSource? EmptyDir { get; init; }

    /// <summary>
    /// Represents an ephemeral volume that is handled by a normal storage driver.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ephemeral")]
    public IoK8SApiCoreV1EphemeralVolumeSource? Ephemeral { get; init; }

    /// <summary>
    /// Represents a Fibre Channel volume. Fibre Channel volumes can only be mounted as read/write once. Fibre Channel volumes support ownership management and SELinux relabeling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fc")]
    public IoK8SApiCoreV1FcvolumeSource? Fc { get; init; }

    /// <summary>
    /// FlexVolume represents a generic volume resource that is provisioned/attached using an exec based plugin.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("flexVolume")]
    public IoK8SApiCoreV1FlexVolumeSource? FlexVolume { get; init; }

    /// <summary>
    /// Represents a Flocker volume mounted by the Flocker agent. One and only one of datasetName and datasetUUID should be set. Flocker volumes do not support ownership management or SELinux relabeling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("flocker")]
    public IoK8SApiCoreV1FlockerVolumeSource? Flocker { get; init; }

    /// <summary>
    /// Represents a Persistent Disk resource in Google Compute Engine.
    /// <para>
    /// A GCE PD must exist before mounting to a container. The disk must also be in the same GCE project and zone as the kubelet. A GCE PD can only be mounted as read/write once or read-only many times. GCE PDs support ownership management and SELinux relabeling.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gcePersistentDisk")]
    public IoK8SApiCoreV1GcepersistentDiskVolumeSource? GcePersistentDisk { get; init; }

    /// <summary>
    /// Represents a volume that is populated with the contents of a git repository. Git repo volumes do not support ownership management. Git repo volumes support SELinux relabeling.
    /// <para>
    /// DEPRECATED: GitRepo is deprecated. To provision a container with a git repo, mount an EmptyDir into an InitContainer that clones the repo using git, then mount the EmptyDir into the Pod's container.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("gitRepo")]
    public IoK8SApiCoreV1GitRepoVolumeSource? GitRepo { get; init; }

    /// <summary>
    /// Represents a Glusterfs mount that lasts the lifetime of a pod. Glusterfs volumes do not support ownership management or SELinux relabeling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glusterfs")]
    public IoK8SApiCoreV1GlusterfsVolumeSource? Glusterfs { get; init; }

    /// <summary>
    /// Represents a host path mapped into a pod. Host path volumes do not support ownership management or SELinux relabeling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hostPath")]
    public IoK8SApiCoreV1HostPathVolumeSource? HostPath { get; init; }

    /// <summary>
    /// ImageVolumeSource represents a image volume resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("image")]
    public IoK8SApiCoreV1ImageVolumeSource? Image { get; init; }

    /// <summary>
    /// Represents an ISCSI disk. ISCSI volumes can only be mounted as read/write once. ISCSI volumes support ownership management and SELinux relabeling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iscsi")]
    public IoK8SApiCoreV1IscsivolumeSource? Iscsi { get; init; }

    /// <summary>
    /// name of the volume. Must be a DNS_LABEL and unique within the pod. More info: https://kubernetes.io/docs/concepts/overview/working-with-objects/names/#names
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

    /// <summary>
    /// Represents an NFS mount that lasts the lifetime of a pod. NFS volumes do not support ownership management or SELinux relabeling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nfs")]
    public IoK8SApiCoreV1NfsvolumeSource? Nfs { get; init; }

    /// <summary>
    /// PersistentVolumeClaimVolumeSource references the user's PVC in the same namespace. This volume finds the bound PV and mounts that volume for the pod. A PersistentVolumeClaimVolumeSource is, essentially, a wrapper around another type of volume that is owned by someone else (the system).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("persistentVolumeClaim")]
    public IoK8SApiCoreV1PersistentVolumeClaimVolumeSource? PersistentVolumeClaim { get; init; }

    /// <summary>
    /// Represents a Photon Controller persistent disk resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("photonPersistentDisk")]
    public IoK8SApiCoreV1PhotonPersistentDiskVolumeSource? PhotonPersistentDisk { get; init; }

    /// <summary>
    /// PortworxVolumeSource represents a Portworx volume resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("portworxVolume")]
    public IoK8SApiCoreV1PortworxVolumeSource? PortworxVolume { get; init; }

    /// <summary>
    /// Represents a projected volume source
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projected")]
    public IoK8SApiCoreV1ProjectedVolumeSource? Projected { get; init; }

    /// <summary>
    /// Represents a Quobyte mount that lasts the lifetime of a pod. Quobyte volumes do not support ownership management or SELinux relabeling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("quobyte")]
    public IoK8SApiCoreV1QuobyteVolumeSource? Quobyte { get; init; }

    /// <summary>
    /// Represents a Rados Block Device mount that lasts the lifetime of a pod. RBD volumes support ownership management and SELinux relabeling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rbd")]
    public IoK8SApiCoreV1RbdvolumeSource? Rbd { get; init; }

    /// <summary>
    /// ScaleIOVolumeSource represents a persistent ScaleIO volume
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scaleIO")]
    public IoK8SApiCoreV1ScaleIovolumeSource? ScaleIo { get; init; }

    /// <summary>
    /// Adapts a Secret into a volume.
    /// <para>
    /// The contents of the target Secret's Data field will be presented in a volume as files using the keys in the Data field as the file names. Secret volumes support ownership management and SELinux relabeling.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("secret")]
    public IoK8SApiCoreV1SecretVolumeSource? Secret { get; init; }

    /// <summary>
    /// Represents a StorageOS persistent volume resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageos")]
    public IoK8SApiCoreV1StorageOsvolumeSource? Storageos { get; init; }

    /// <summary>
    /// Represents a vSphere volume resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vsphereVolume")]
    public IoK8SApiCoreV1VsphereVirtualDiskVolumeSource? VsphereVolume { get; init; }
}
