using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// NodeAllocatableMapping defines how a DRA allocation directly translates into a node allocatable resource quantity. The mapping can be derived from either the count of allocated devices (via deviceMultiplier) or the specific capacity consumed (via capacityKey and capacityMultiplier). These options are mutually exclusive. Kubelet adds this mapped resource quantity from claim to both requests and limits at the pod-level cgroup, and to limits at the container-level cgroup for each container referencing the claim.
/// </summary>
public record IoK8SApiResourceV1Beta2NodeAllocatableMapping
{
    /// <summary>
    /// CapacityKey references a capacity name defined as a key in the <c>spec.devices[*].capacity</c> map. When this field is set, the value associated with this key in the <c>status.allocation.devices.results[*].consumedCapacity</c> map (for a specific claim allocation) determines the base quantity for the node allocatable resource. <c>capacityMultiplier</c> must also be set and is multiplied with the base quantity. For example, if <c>spec.devices[*].capacity</c> has an entry "dra.example.com/memory": "128Gi", and this field is set to "dra.example.com/memory", then for a claim allocation that consumes { "dra.example.com/memory": "4Gi" } the base quantity for the node allocatable resource mapping will be "4Gi". The final node allocatable resource amount is <c>consumedCapacity[capacityKey]</c> * <c>capacityMultiplier</c>.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacityKey")]
    public string? CapacityKey { get; init; }

    /// <summary>
    /// Quantity is a fixed-point representation of a number. It provides convenient marshaling/unmarshaling in JSON and YAML, in addition to String() and AsInt64() accessors.
    /// <para>
    /// The serialization format is:
    /// </para>
    /// <para>
    /// <code>
    /// </para>
    /// <para>
    /// 	(Note that &lt;suffix&gt; may be empty, from the "" case in &lt;decimalSI&gt;.)
    /// </para>
    /// <para>
    /// &lt;digit&gt;           ::= 0 | 1 | ... | 9 &lt;digits&gt;          ::= &lt;digit&gt; | &lt;digit&gt;&lt;digits&gt; &lt;number&gt;          ::= &lt;digits&gt; | &lt;digits&gt;.&lt;digits&gt; | &lt;digits&gt;. | .&lt;digits&gt; &lt;sign&gt;            ::= "+" | "-" &lt;signedNumber&gt;    ::= &lt;number&gt; | &lt;sign&gt;&lt;number&gt; &lt;suffix&gt;          ::= &lt;binarySI&gt; | &lt;decimalExponent&gt; | &lt;decimalSI&gt; &lt;binarySI&gt;        ::= Ki | Mi | Gi | Ti | Pi | Ei
    /// </para>
    /// <para>
    /// 	(International System of units; See: http://physics.nist.gov/cuu/Units/binary.html)
    /// </para>
    /// <para>
    /// &lt;decimalSI&gt;       ::= m | "" | k | M | G | T | P | E
    /// </para>
    /// <para>
    /// 	(Note that 1024 = 1Ki but 1000 = 1k; I didn't choose the capitalization.)
    /// </para>
    /// <para>
    /// &lt;decimalExponent&gt; ::= "e" &lt;signedNumber&gt; | "E" &lt;signedNumber&gt; ```
    /// </para>
    /// <para>
    /// No matter which of the three exponent forms is used, no quantity may represent a number greater than 2^63-1 in magnitude, nor may it have more than 3 decimal places. Numbers larger or more precise will be capped or rounded up. (E.g.: 0.1m will rounded up to 1m.) This may be extended in the future if we require larger or smaller quantities.
    /// </para>
    /// <para>
    /// When a Quantity is parsed from a string, it will remember the type of suffix it had, and will use the same type again when it is serialized.
    /// </para>
    /// <para>
    /// Before serializing, Quantity will be put in "canonical form". This means that Exponent/suffix will be adjusted up or down (with a corresponding increase or decrease in Mantissa) such that:
    /// </para>
    /// <list type="bullet">
    ///   <item><description>No precision is lost - No fractional digits will be emitted - The exponent (or suffix) is as large as possible.</description></item>
    /// </list>
    /// <para>
    /// The sign will be omitted unless the number is negative.
    /// </para>
    /// <para>
    /// Examples:
    /// </para>
    /// <list type="bullet">
    ///   <item><description>1.5 will be serialized as "1500m" - 1.5Gi will be serialized as "1536Mi"</description></item>
    /// </list>
    /// <para>
    /// Note that the quantity will NEVER be internally represented by a floating point number. That is the whole point of this exercise.
    /// </para>
    /// <para>
    /// Non-canonical values will still parse as long as they are well formed, but will be re-emitted in their canonical form. (So always use canonical form, or don't diff.)
    /// </para>
    /// <para>
    /// This format is intended to make it difficult to use these numbers without writing some sort of special handling code in the hopes that that will cause implementors to also use a fixed point implementation.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("capacityMultiplier")]
    public string? CapacityMultiplier { get; init; }

    /// <summary>
    /// Quantity is a fixed-point representation of a number. It provides convenient marshaling/unmarshaling in JSON and YAML, in addition to String() and AsInt64() accessors.
    /// <para>
    /// The serialization format is:
    /// </para>
    /// <para>
    /// <code>
    /// </para>
    /// <para>
    /// 	(Note that &lt;suffix&gt; may be empty, from the "" case in &lt;decimalSI&gt;.)
    /// </para>
    /// <para>
    /// &lt;digit&gt;           ::= 0 | 1 | ... | 9 &lt;digits&gt;          ::= &lt;digit&gt; | &lt;digit&gt;&lt;digits&gt; &lt;number&gt;          ::= &lt;digits&gt; | &lt;digits&gt;.&lt;digits&gt; | &lt;digits&gt;. | .&lt;digits&gt; &lt;sign&gt;            ::= "+" | "-" &lt;signedNumber&gt;    ::= &lt;number&gt; | &lt;sign&gt;&lt;number&gt; &lt;suffix&gt;          ::= &lt;binarySI&gt; | &lt;decimalExponent&gt; | &lt;decimalSI&gt; &lt;binarySI&gt;        ::= Ki | Mi | Gi | Ti | Pi | Ei
    /// </para>
    /// <para>
    /// 	(International System of units; See: http://physics.nist.gov/cuu/Units/binary.html)
    /// </para>
    /// <para>
    /// &lt;decimalSI&gt;       ::= m | "" | k | M | G | T | P | E
    /// </para>
    /// <para>
    /// 	(Note that 1024 = 1Ki but 1000 = 1k; I didn't choose the capitalization.)
    /// </para>
    /// <para>
    /// &lt;decimalExponent&gt; ::= "e" &lt;signedNumber&gt; | "E" &lt;signedNumber&gt; ```
    /// </para>
    /// <para>
    /// No matter which of the three exponent forms is used, no quantity may represent a number greater than 2^63-1 in magnitude, nor may it have more than 3 decimal places. Numbers larger or more precise will be capped or rounded up. (E.g.: 0.1m will rounded up to 1m.) This may be extended in the future if we require larger or smaller quantities.
    /// </para>
    /// <para>
    /// When a Quantity is parsed from a string, it will remember the type of suffix it had, and will use the same type again when it is serialized.
    /// </para>
    /// <para>
    /// Before serializing, Quantity will be put in "canonical form". This means that Exponent/suffix will be adjusted up or down (with a corresponding increase or decrease in Mantissa) such that:
    /// </para>
    /// <list type="bullet">
    ///   <item><description>No precision is lost - No fractional digits will be emitted - The exponent (or suffix) is as large as possible.</description></item>
    /// </list>
    /// <para>
    /// The sign will be omitted unless the number is negative.
    /// </para>
    /// <para>
    /// Examples:
    /// </para>
    /// <list type="bullet">
    ///   <item><description>1.5 will be serialized as "1500m" - 1.5Gi will be serialized as "1536Mi"</description></item>
    /// </list>
    /// <para>
    /// Note that the quantity will NEVER be internally represented by a floating point number. That is the whole point of this exercise.
    /// </para>
    /// <para>
    /// Non-canonical values will still parse as long as they are well formed, but will be re-emitted in their canonical form. (So always use canonical form, or don't diff.)
    /// </para>
    /// <para>
    /// This format is intended to make it difficult to use these numbers without writing some sort of special handling code in the hopes that that will cause implementors to also use a fixed point implementation.
    /// </para>
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("deviceMultiplier")]
    public string? DeviceMultiplier { get; init; }
}
