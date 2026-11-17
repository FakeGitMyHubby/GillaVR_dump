namespace Newtonsoft.Json.Bson;

[Obsolete("BSON reading and writing has been moved to its own package. See https://www.nuget.org/packages/Newtonsoft.Json.Bson for more details.")]
public class BsonWriter : JsonWriter
{
	private readonly BsonBinaryWriter _writer; //Field offset: 0x60
	private BsonToken _root; //Field offset: 0x68
	private BsonToken _parent; //Field offset: 0x70
	private string _propertyName; //Field offset: 0x78

	public DateTimeKind DateTimeKindHandling
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public BsonWriter(Stream stream) { }

	public BsonWriter(BinaryWriter writer) { }

	private void AddParent(BsonToken container) { }

	internal void AddToken(BsonToken token) { }

	private void AddValue(object value, BsonType type) { }

	public override void Close() { }

	public override void Flush() { }

	public DateTimeKind get_DateTimeKindHandling() { }

	private void RemoveParent() { }

	public void set_DateTimeKindHandling(DateTimeKind value) { }

	public override void WriteComment(string text) { }

	protected override void WriteEnd(JsonToken token) { }

	public override void WriteNull() { }

	public void WriteObjectId(byte[] value) { }

	public override void WritePropertyName(string name) { }

	public override void WriteRaw(string json) { }

	public override void WriteRawValue(string json) { }

	public void WriteRegex(string pattern, string options) { }

	public override void WriteStartArray() { }

	public override void WriteStartConstructor(string name) { }

	public override void WriteStartObject() { }

	public override void WriteUndefined() { }

	public override void WriteValue(object value) { }

	public override void WriteValue(Uri value) { }

	public override void WriteValue(TimeSpan value) { }

	public override void WriteValue(Guid value) { }

	public override void WriteValue(byte[] value) { }

	public override void WriteValue(DateTimeOffset value) { }

	public override void WriteValue(DateTime value) { }

	public override void WriteValue(decimal value) { }

	[CLSCompliant(False)]
	public override void WriteValue(sbyte value) { }

	public override void WriteValue(byte value) { }

	[CLSCompliant(False)]
	public override void WriteValue(ushort value) { }

	public override void WriteValue(short value) { }

	public override void WriteValue(bool value) { }

	public override void WriteValue(double value) { }

	public override void WriteValue(float value) { }

	[CLSCompliant(False)]
	public override void WriteValue(ulong value) { }

	public override void WriteValue(long value) { }

	[CLSCompliant(False)]
	public override void WriteValue(uint value) { }

	public override void WriteValue(int value) { }

	public override void WriteValue(char value) { }

	public override void WriteValue(string value) { }

}

