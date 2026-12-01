namespace System.ComponentModel;

public class WarningException : SystemException
{
	private readonly string <HelpUrl>k__BackingField; //Field offset: 0x90
	private readonly string <HelpTopic>k__BackingField; //Field offset: 0x98

	public string HelpTopic
	{
		 get { } //Length: 8
	}

	public string HelpUrl
	{
		 get { } //Length: 8
	}

	public WarningException() { }

	public WarningException(string message) { }

	public WarningException(string message, string helpUrl) { }

	public WarningException(string message, Exception innerException) { }

	public WarningException(string message, string helpUrl, string helpTopic) { }

	protected WarningException(SerializationInfo info, StreamingContext context) { }

	public string get_HelpTopic() { }

	public string get_HelpUrl() { }

	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

