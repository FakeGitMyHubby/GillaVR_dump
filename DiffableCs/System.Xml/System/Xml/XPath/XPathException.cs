namespace System.Xml.XPath;

public class XPathException : SystemException
{
	private string res; //Field offset: 0x90
	private string[] args; //Field offset: 0x98
	private string message; //Field offset: 0xA0

	public override string Message
	{
		 get { } //Length: 24
	}

	protected XPathException(SerializationInfo info, StreamingContext context) { }

	public XPathException() { }

	public XPathException(string message, Exception innerException) { }

	private XPathException(string res, string[] args) { }

	private XPathException(string res, string[] args, Exception inner) { }

	internal static XPathException Create(string res) { }

	internal static XPathException Create(string res, string arg) { }

	internal static XPathException Create(string res, string arg, string arg2) { }

	private static string CreateMessage(string res, string[] args) { }

	public override string get_Message() { }

	public override void GetObjectData(SerializationInfo info, StreamingContext context) { }

}

