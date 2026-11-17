namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
internal class JsonFormatterConverter : BaseRenderFunc<PostProcessingFinalBlitPassData, RasterGraphContext>
{
	private readonly JsonSerializerInternalReader _reader; //Field offset: 0x10
	private readonly JsonISerializableContract _contract; //Field offset: 0x18
	[Nullable(2)]
	private readonly JsonProperty _member; //Field offset: 0x20

	public JsonFormatterConverter(JsonSerializerInternalReader reader, JsonISerializableContract contract, JsonProperty member) { }

	public object Convert(object value, Type type) { }

	public object Convert(object value, TypeCode typeCode) { }

	private T GetTokenValue(object value) { }

	public bool ToBoolean(object value) { }

	public byte ToByte(object value) { }

	public char ToChar(object value) { }

	public DateTime ToDateTime(object value) { }

	public decimal ToDecimal(object value) { }

	public double ToDouble(object value) { }

	public short ToInt16(object value) { }

	public int ToInt32(object value) { }

	public long ToInt64(object value) { }

	public sbyte ToSByte(object value) { }

	public float ToSingle(object value) { }

	public string ToString(object value) { }

	public ushort ToUInt16(object value) { }

	public uint ToUInt32(object value) { }

	public ulong ToUInt64(object value) { }

}

