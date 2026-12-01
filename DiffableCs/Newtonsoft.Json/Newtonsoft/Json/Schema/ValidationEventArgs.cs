namespace Newtonsoft.Json.Schema;

public class ValidationEventArgs : EventArgs
{
	private readonly JsonSchemaException _ex; //Field offset: 0x10

	public JsonSchemaException Exception
	{
		 get { } //Length: 8
	}

	public string Message
	{
		 get { } //Length: 28
	}

	public string Path
	{
		 get { } //Length: 24
	}

	internal ValidationEventArgs(JsonSchemaException ex) { }

	public JsonSchemaException get_Exception() { }

	public string get_Message() { }

	public string get_Path() { }

}

