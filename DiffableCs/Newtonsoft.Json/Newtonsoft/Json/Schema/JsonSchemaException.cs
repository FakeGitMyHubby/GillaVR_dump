namespace Newtonsoft.Json.Schema;

public class JsonSchemaException : JsonException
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

	public JsonSchemaException() { }

	public JsonSchemaException(string message) { }

	public JsonSchemaException(string message, Exception innerException) { }

	public JsonSchemaException(SerializationInfo info, StreamingContext context) { }

	internal JsonSchemaException(string message, Exception innerException, string path, int lineNumber, int linePosition) { }

	public int get_LineNumber() { }

	public int get_LinePosition() { }

	public string get_Path() { }

}

