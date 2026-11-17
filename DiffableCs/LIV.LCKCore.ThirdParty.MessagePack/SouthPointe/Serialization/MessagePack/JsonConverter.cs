namespace SouthPointe.Serialization.MessagePack;

public class JsonConverter
{
	private readonly SerializationContext context; //Field offset: 0x10
	private readonly FormatReader reader; //Field offset: 0x18
	private readonly StringBuilder builder; //Field offset: 0x20
	private int indentationSize; //Field offset: 0x28

	private JsonConverter(Stream stream, SerializationContext context = null) { }

	private JsonConverter Append(string str) { }

	private JsonConverter AppendIfPretty(string str) { }

	private JsonConverter AppendQuotedString(string str) { }

	private JsonConverter AppendStream() { }

	public static string Encode(Stream stream, SerializationContext context = null) { }

	private JsonConverter Indent() { }

	private void ReadArray(Format format) { }

	private void ReadExt(Format format) { }

	private void ReadMap(Format format) { }

	private void StringifyBinary(byte[] bytes) { }

	public override string ToString() { }

	private JsonConverter ValueSeparator() { }

}

