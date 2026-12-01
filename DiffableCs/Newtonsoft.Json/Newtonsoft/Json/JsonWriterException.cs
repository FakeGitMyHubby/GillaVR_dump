namespace Newtonsoft.Json;

public class JsonWriterException : JsonException
{
	private readonly string <Path>k__BackingField; //Field offset: 0x90

	public string Path
	{
		 get { } //Length: 8
	}

	public JsonWriterException() { }

	public JsonWriterException(string message) { }

	public JsonWriterException(string message, Exception innerException) { }

	public JsonWriterException(SerializationInfo info, StreamingContext context) { }

	public JsonWriterException(string message, string path, Exception innerException) { }

	internal static JsonWriterException Create(JsonWriter writer, string message, Exception ex) { }

	internal static JsonWriterException Create(string path, string message, Exception ex) { }

	public string get_Path() { }

}

