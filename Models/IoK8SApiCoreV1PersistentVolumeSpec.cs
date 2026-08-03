using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// PersistentVolumeSpec is the specification of a persistent volume.
/// </summary>
public record IoK8SApiCoreV1PersistentVolumeSpec
{
    /// <summary>
    /// accessModes contains all ways the volume can be mounted. More info: https://kubernetes.io/docs/concepts/storage/persistent-volumes#access-modes
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accessModes")]
    public IReadOnlyList<string>? AccessModes { get; init; }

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
    public IoK8SApiCoreV1AzureFilePersistentVolumeSource? AzureFile { get; init; }

    /// <summary>
    /// capacity is the description of the persistent volume's resources and capacity. More info: https://kubernetes.io/docs/concepts/storage/persistent-volumes#capacity
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacity")]
    public IReadOnlyDictionary<string, string>? Capacity { get; init; }

    /// <summary>
    /// Represents a Ceph Filesystem mount that lasts the lifetime of a pod Cephfs volumes do not support ownership management or SELinux relabeling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cephfs")]
    public IoK8SApiCoreV1CephFspersistentVolumeSource? Cephfs { get; init; }

    /// <summary>
    /// Represents a cinder volume resource in Openstack. A Cinder volume must exist before mounting to a container. The volume must also be in the same region as the kubelet. Cinder volumes support ownership management and SELinux relabeling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cinder")]
    public IoK8SApiCoreV1CinderPersistentVolumeSource? Cinder { get; init; }

    /// <summary>
    /// ObjectReference contains enough information to let you inspect or modify the referred object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("claimRef")]
    public IoK8SApiCoreV1ObjectReference? ClaimRef { get; init; }

    /// <summary>
    /// Represents storage that is managed by an external CSI volume driver
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("csi")]
    public IoK8SApiCoreV1CsipersistentVolumeSource? Csi { get; init; }

    /// <summary>
    /// Represents a Fibre Channel volume. Fibre Channel volumes can only be mounted as read/write once. Fibre Channel volumes support ownership management and SELinux relabeling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("fc")]
    public IoK8SApiCoreV1FcvolumeSource? Fc { get; init; }

    /// <summary>
    /// FlexPersistentVolumeSource represents a generic persistent volume resource that is provisioned/attached using an exec based plugin.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("flexVolume")]
    public IoK8SApiCoreV1FlexPersistentVolumeSource? FlexVolume { get; init; }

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
    /// Represents a Glusterfs mount that lasts the lifetime of a pod. Glusterfs volumes do not support ownership management or SELinux relabeling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("glusterfs")]
    public IoK8SApiCoreV1GlusterfsPersistentVolumeSource? Glusterfs { get; init; }

    /// <summary>
    /// Represents a host path mapped into a pod. Host path volumes do not support ownership management or SELinux relabeling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("hostPath")]
    public IoK8SApiCoreV1HostPathVolumeSource? HostPath { get; init; }

    /// <summary>
    /// ISCSIPersistentVolumeSource represents an ISCSI disk. ISCSI volumes can only be mounted as read/write once. ISCSI volumes support ownership management and SELinux relabeling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("iscsi")]
    public IoK8SApiCoreV1IscsipersistentVolumeSource? Iscsi { get; init; }

    /// <summary>
    /// Local represents directly-attached storage with node affinity
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("local")]
    public IoK8SApiCoreV1LocalVolumeSource? Local { get; init; }

    /// <summary>
    /// mountOptions is the list of mount options, e.g. ["ro", "soft"]. Not validated - mount will simply fail if one is invalid. More info: https://kubernetes.io/docs/concepts/storage/persistent-volumes/#mount-options
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mountOptions")]
    public IReadOnlyList<string>? MountOptions { get; init; }

    /// <summary>
    /// Represents an NFS mount that lasts the lifetime of a pod. NFS volumes do not support ownership management or SELinux relabeling.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nfs")]
    public IoK8SApiCoreV1NfsvolumeSource? Nfs { get; init; }

    /// <summary>
    /// VolumeNodeAffinity defines constraints that limit what nodes this volume can be accessed from.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nodeAffinity")]
    public IoK8SApiCoreV1VolumeNodeAffinity? NodeAffinity { get; init; }

    /// <summary>
    /// persistentVolumeReclaimPolicy defines what happens to a persistent volume when released from its claim. Valid options are Retain (default for manually created PersistentVolumes), Delete (default for dynamically provisioned PersistentVolumes), and Recycle (deprecated). Recycle must be supported by the volume plugin underlying this PersistentVolume. More info: https://kubernetes.io/docs/concepts/storage/persistent-volumes#reclaiming
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("persistentVolumeReclaimPolicy")]
    public string? PersistentVolumeReclaimPolicy { get; init; }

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
    public IoK8SApiCoreV1RbdpersistentVolumeSource? Rbd { get; init; }

    /// <summary>
    /// ScaleIOPersistentVolumeSource represents a persistent ScaleIO volume
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scaleIO")]
    public IoK8SApiCoreV1ScaleIopersistentVolumeSource? ScaleIo { get; init; }

    /// <summary>
    /// storageClassName is the name of StorageClass to which this persistent volume belongs. Empty value means that this volume does not belong to any StorageClass.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageClassName")]
    public string? StorageClassName { get; init; }

    /// <summary>
    /// Represents a StorageOS persistent volume resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("storageos")]
    public IoK8SApiCoreV1StorageOspersistentVolumeSource? Storageos { get; init; }

    /// <summary>
    /// Name of VolumeAttributesClass to which this persistent volume belongs. Empty value is not allowed. When this field is not set, it indicates that this volume does not belong to any VolumeAttributesClass. This field is mutable and can be changed by the CSI driver after a volume has been updated successfully to a new class. For an unbound PersistentVolume, the volumeAttributesClassName will be matched with unbound PersistentVolumeClaims during the binding process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumeAttributesClassName")]
    public string? VolumeAttributesClassName { get; init; }

    /// <summary>
    /// volumeMode defines if a volume is intended to be used with a formatted filesystem or to remain in raw block state. Value of Filesystem is implied when not included in spec.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumeMode")]
    public string? VolumeMode { get; init; }

    /// <summary>
    /// Represents a vSphere volume resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("vsphereVolume")]
    public IoK8SApiCoreV1VsphereVirtualDiskVolumeSource? VsphereVolume { get; init; }
}
