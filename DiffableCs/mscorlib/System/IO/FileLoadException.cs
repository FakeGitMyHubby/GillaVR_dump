namespace System.IO;

public class FileLoadException : IOException
{
	private readonly string <FileName>k__BackingField; //Field offset: 0x90
	private readonly string <FusionLog>k__BackingField; //Field offset: 0x98

	public string FileName
	{
		 get { } //Length: 8
	}

	public string FusionLog
	{
		 get { } //Length: 8
	}

	public override string Message
	{
		 get { } //Length: 64
	}

	public FileLoadException() { }

	public FileLoadException(string message) { }

	protected FileLoadException(SerializationInfo info, StreamingContext context) { }

	internal static string FormatFileLoadExceptionMessage(string fileName, int hResult) { }

	public string get_FileName() { }

	public string get_FusionLog() { }

	public override string get_Message() { }

	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

	public override string ToString() { }

}

