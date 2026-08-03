using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ControllerRevision implements an immutable snapshot of state data. Clients are responsible for serializing and deserializing the objects that contain their internal state. Once a ControllerRevision has been successfully created, it can not be updated. The API Server will fail validation of all requests that attempt to mutate the Data field. ControllerRevisions may, however, be deleted. Note that, due to its use by both the DaemonSet and StatefulSet controllers for update and rollback, this object is beta. However, it may be subject to name and representation changes in future releases, and clients should not depend on its stability. It is primarily for internal use by controllers.
/// </summary>
public record IoK8SApiAppsV1ControllerRevision
{
    /// <summary>
    /// APIVersion defines the versioned schema of this representation of an object. Servers should convert recognized schemas to the latest internal value, and may reject unrecognized values. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#resources
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("apiVersion")]
    public string? ApiVersion { get; init; }

    /// <summary>
    /// RawExtension is used to hold extensions in external versions.
    /// <para>
    /// To use this, make a field which has RawExtension as its type in your external, versioned struct, and Object in your internal struct. You also need to register your various plugin types.
    /// </para>
    /// <para>
    /// // Internal package:
    /// </para>
    /// <para>
    /// 	type MyAPIObject struct {
    /// 		runtime.TypeMeta <c>json:""</c>
    /// 		MyPlugin runtime.Object <c>json:"myPlugin"</c>
    /// 	}
    /// </para>
    /// <para>
    /// 	type PluginA struct {
    /// 		AOption string <c>json:"aOption"</c>
    /// 	}
    /// </para>
    /// <para>
    /// // External package:
    /// </para>
    /// <para>
    /// 	type MyAPIObject struct {
    /// 		runtime.TypeMeta <c>json:""</c>
    /// 		MyPlugin runtime.RawExtension <c>json:"myPlugin"</c>
    /// 	}
    /// </para>
    /// <para>
    /// 	type PluginA struct {
    /// 		AOption string <c>json:"aOption"</c>
    /// 	}
    /// </para>
    /// <para>
    /// // On the wire, the JSON will look something like this:
    /// </para>
    /// <para>
    /// 	{
    /// 		"kind":"MyAPIObject",
    /// 		"apiVersion":"v1",
    /// 		"myPlugin": {
    /// 			"kind":"PluginA",
    /// 			"aOption":"foo",
    /// 		},
    /// 	}
    /// </para>
    /// <para>
    /// So what happens? Decode first uses json or yaml to unmarshal the serialized data into your external MyAPIObject. That causes the raw JSON to be stored, but not unpacked. The next step is to copy (using pkg/conversion) into the internal struct. The runtime package's DefaultScheme has conversion functions installed which will unpack the JSON stored in RawExtension, turning it into the correct object type, and storing it in the Object. (TODO: In the case where the object is of an unknown type, a runtime.Unknown object will be created and stored.)
    /// </para>
    /// </summary>
    [JsonPropertyName("data")]
    public required object Data { get; init; }

    /// <summary>
    /// Kind is a string value representing the REST resource this object represents. Servers may infer this from the endpoint the client submits requests to. Cannot be updated. In CamelCase. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#types-kinds
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("kind")]
    public string? Kind { get; init; }

    /// <summary>
    /// ObjectMeta is metadata that all persisted resources must have, which includes all objects users must create.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("metadata")]
    public IoK8SApimachineryPkgApisMetaV1ObjectMeta? Metadata { get; init; }

    /// <summary>
    /// Revision indicates the revision of the state represented by Data.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("revision")]
    public long? Revision { get; init; }
}
