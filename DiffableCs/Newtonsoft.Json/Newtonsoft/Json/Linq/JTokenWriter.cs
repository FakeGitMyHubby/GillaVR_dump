namespace Newtonsoft.Json.Linq;

public class JTokenWriter : JsonWriter
{
	private JContainer _token; //Field offset: 0x60
	private JContainer _parent; //Field offset: 0x68
	private JValue _value; //Field offset: 0x70
	private JToken _current; //Field offset: 0x78

	public JToken CurrentToken
	{
		 get { } //Length: 8
	}

	public JToken Token
	{
		 get { } //Length: 28
	}

	public JTokenWriter(JContainer container) { }

	public JTokenWriter() { }

	internal void AddJValue(JValue value, JsonToken token) { }

	private void AddParent(JContainer container) { }

	private void AddRawValue(object value, JTokenType type, JsonToken token) { }

	public override void Close() { }

	public override void Flush() { }

	public JToken get_CurrentToken() { }

	public JToken get_Token() { }

	private void RemoveParent() { }

	public override void WriteComment(string text) { }

	protected override void WriteEnd(JsonToken token) { }

	public override void WriteNull() { }

	public override void WritePropertyName(string name) { }

	public override void WriteRaw(string json) { }

	public override void WriteStartArray() { }

	public override void WriteStartConstructor(string name) { }

	public override void WriteStartObject() { }

	internal override void WriteToken(JsonReader reader, bool writeChildren, bool writeDateConstructorAsDate, bool writeComments) { }

	internal override Task WriteTokenAsync(JsonReader reader, bool writeChildren, bool writeDateConstructorAsDate, bool writeComments, CancellationToken cancellationToken) { }

	public override void WriteUndefined() { }

	public override void WriteValue(Guid value) { }

	public override void WriteValue(TimeSpan value) { }

	public override void WriteValue(byte[] value) { }

	public override void WriteValue(DateTimeOffset value) { }

	public override void WriteValue(DateTime value) { }

	public override void WriteValue(decimal value) { }

	public override void WriteValue(sbyte value) { }

	public override void WriteValue(byte value) { }

	public override void WriteValue(char value) { }

	public override void WriteValue(ushort value) { }

	public override void WriteValue(bool value) { }

	public override void WriteValue(double value) { }

	public override void WriteValue(float value) { }

	public override void WriteValue(ulong value) { }

	public override void WriteValue(long value) { }

	public override void WriteValue(uint value) { }

	public override void WriteValue(int value) { }

	public override void WriteValue(string value) { }

	public override void WriteValue(Uri value) { }

	public override void WriteValue(short value) { }

	public override void WriteValue(object value) { }

}

