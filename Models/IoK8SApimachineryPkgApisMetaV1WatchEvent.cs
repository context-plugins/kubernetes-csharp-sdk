using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// Event represents a single event to a watched resource.
/// </summary>
public record IoK8SApimachineryPkgApisMetaV1WatchEvent
{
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
    [JsonPropertyName("object")]
    public required object Object { get; init; }

    [JsonPropertyName("type")]
    public required string Type { get; init; }
}
