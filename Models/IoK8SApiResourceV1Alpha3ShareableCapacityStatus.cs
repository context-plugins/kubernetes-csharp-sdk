using System.Text.Json.Serialization;

namespace Kubernetes.Models;

/// <summary>
/// ShareableCapacityStatus reports aggregate amounts for a single shareable capacity key.
/// </summary>
public record IoK8SApiResourceV1Alpha3ShareableCapacityStatus
{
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
    [JsonPropertyName("available")]
    public required string Available { get; init; }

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
    [JsonPropertyName("consumed")]
    public required string Consumed { get; init; }

    /// <summary>
    /// Name is the capacity name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; init; }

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
    [JsonPropertyName("total")]
    public required string Total { get; init; }
}
