namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
internal class TraceJsonWriter : JsonWriter
{
	private readonly JsonWriter _innerWriter; //Field offset: 0x60
	private readonly JsonTextWriter _textWriter; //Field offset: 0x68
	private readonly StringWriter _sw; //Field offset: 0x70

	public TraceJsonWriter(JsonWriter innerWriter) { }

	public override void Close() { }

	public override void Flush() { }

	public string GetSerializedJsonMessage() { }

	[NullableContext(2)]
	public override void WriteComment(string text) { }

	public override void WriteEndArray() { }

	public override void WriteEndConstructor() { }

	public override void WriteEndObject() { }

	public override void WriteNull() { }

	public override void WritePropertyName(string name, bool escape) { }

	public override void WritePropertyName(string name) { }

	[NullableContext(2)]
	public override void WriteRaw(string json) { }

	[NullableContext(2)]
	public override void WriteRawValue(string json) { }

	public override void WriteStartArray() { }

	public override void WriteStartConstructor(string name) { }

	public override void WriteStartObject() { }

	public override void WriteUndefined() { }

	public override void WriteValue(TimeSpan value) { }

	public override void WriteValue(Nullable<decimal> value) { }

	public override void WriteValue(Nullable<TimeSpan> value) { }

	[NullableContext(2)]
	public override void WriteValue(string value) { }

	public override void WriteValue(uint value) { }

	public override void WriteValue(ushort value) { }

	public override void WriteValue(ulong value) { }

	public override void WriteValue(Nullable<ulong> value) { }

	[NullableContext(2)]
	public override void WriteValue(Uri value) { }

	public override void WriteValue(Nullable<short> value) { }

	public override void WriteValue(Nullable<ushort> value) { }

	public override void WriteValue(Nullable<uint> value) { }

	public override void WriteValue(short value) { }

	public override void WriteValue(Nullable<sbyte> value) { }

	public override void WriteValue(sbyte value) { }

	public override void WriteValue(bool value) { }

	public override void WriteValue(Nullable<bool> value) { }

	public override void WriteValue(byte value) { }

	public override void WriteValue(Nullable<byte> value) { }

	public override void WriteValue(char value) { }

	public override void WriteValue(Nullable<char> value) { }

	[NullableContext(2)]
	public override void WriteValue(byte[] value) { }

	public override void WriteValue(DateTime value) { }

	public override void WriteValue(Nullable<DateTime> value) { }

	public override void WriteValue(DateTimeOffset value) { }

	public override void WriteValue(decimal value) { }

	public override void WriteValue(Nullable<DateTimeOffset> value) { }

	public override void WriteValue(double value) { }

	public override void WriteValue(Nullable<double> value) { }

	public override void WriteValue(float value) { }

	public override void WriteValue(Nullable<float> value) { }

	public override void WriteValue(Guid value) { }

	public override void WriteValue(Nullable<Guid> value) { }

	public override void WriteValue(int value) { }

	public override void WriteValue(Nullable<int> value) { }

	public override void WriteValue(long value) { }

	public override void WriteValue(Nullable<long> value) { }

	[NullableContext(2)]
	public override void WriteValue(object value) { }

	public override void WriteWhitespace(string ws) { }

}

