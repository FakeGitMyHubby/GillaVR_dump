namespace System.Configuration;

public class ConfigurationException : SystemException
{

	public virtual string BareMessage
	{
		 get { } //Length: 56
	}

	public virtual string Filename
	{
		 get { } //Length: 56
	}

	public virtual int Line
	{
		 get { } //Length: 56
	}

	public ConfigurationException() { }

	protected ConfigurationException(SerializationInfo info, StreamingContext context) { }

	public ConfigurationException(string message) { }

	public ConfigurationException(string message, Exception inner) { }

	public ConfigurationException(string message, Exception inner, string filename, int line) { }

	public ConfigurationException(string message, Exception inner, XmlNode node) { }

	public ConfigurationException(string message, string filename, int line) { }

	public ConfigurationException(string message, XmlNode node) { }

	public virtual string get_BareMessage() { }

	public virtual string get_Filename() { }

	public virtual int get_Line() { }

	public static string GetXmlNodeFilename(XmlNode node) { }

	public static int GetXmlNodeLineNumber(XmlNode node) { }

}

