using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// AllocatedDeviceStatus contains the status of an allocated device, if the driver chooses to report it. This may include driver-specific information.
/// <para>
/// The combination of Driver, Pool, Device, and ShareID must match the corresponding key in Status.Allocation.Devices.
/// </para>
/// </summary>
public record IoK8SApiResourceV1Beta1AllocatedDeviceStatus
{
    /// <summary>
    /// Conditions contains the latest observation of the device's state. If the device has been configured according to the class and claim config references, the <c>Ready</c> condition should be True.
    /// <para>
    /// Must not contain more than 8 entries.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("conditions")]
    public IReadOnlyList<IoK8SApimachineryPkgApisMetaV1Condition>? Conditions { get; init; }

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
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("data")]
    public object? Data { get; init; }

    /// <summary>
    /// Device references one device instance via its name in the driver's resource pool. It must be a DNS label.
    /// </summary>
    [JsonPropertyName("device")]
    public required string Device { get; init; }

    /// <summary>
    /// Driver specifies the name of the DRA driver whose kubelet plugin should be invoked to process the allocation once the claim is needed on a node.
    /// <para>
    /// Must be a DNS subdomain and should end with a DNS domain owned by the vendor of the driver. It should use only lower case characters.
    /// </para>
    /// </summary>
    [JsonPropertyName("driver")]
    public required string Driver { get; init; }

    /// <summary>
    /// NetworkDeviceData provides network-related details for the allocated device. This information may be filled by drivers or other components to configure or identify the device within a network context.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("networkData")]
    public IoK8SApiResourceV1Beta1NetworkDeviceData? NetworkData { get; init; }

    /// <summary>
    /// This name together with the driver name and the device name field identify which device was allocated (<c>&lt;driver name&gt;/&lt;pool name&gt;/&lt;device name&gt;</c>).
    /// <para>
    /// Must not be longer than 253 characters and may contain one or more DNS sub-domains separated by slashes.
    /// </para>
    /// </summary>
    [JsonPropertyName("pool")]
    public required string Pool { get; init; }

    /// <summary>
    /// ShareID uniquely identifies an individual allocation share of the device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("shareID")]
    public string? ShareId { get; init; }
}
