namespace Newtonsoft.Json;

public class JsonReaderException : JsonException
{
	private readonly int <LineNumber>k__BackingField; //Field offset: 0x8C
	private readonly int <LinePosition>k__BackingField; //Field offset: 0x90
	private readonly string <Path>k__BackingField; //Field offset: 0x98

	public int LineNumber
	{
		 get { } //Length: 8
	}

	public int LinePosition
	{
		 get { } //Length: 8
	}

	public string Path
	{
		 get { } //Length: 8
	}

	public JsonReaderException() { }

	public JsonReaderException(string message) { }

	public JsonReaderException(string message, Exception innerException) { }

	public JsonReaderException(SerializationInfo info, StreamingContext context) { }

	public JsonReaderException(string message, string path, int lineNumber, int linePosition, Exception innerException) { }

	internal static JsonReaderException Create(JsonReader reader, string message) { }

	internal static JsonReaderException Create(JsonReader reader, string message, Exception ex) { }

	internal static JsonReaderException Create(IJsonLineInfo lineInfo, string path, string message, Exception ex) { }

	public int get_LineNumber() { }

	public int get_LinePosition() { }

	public string get_Path() { }

}

