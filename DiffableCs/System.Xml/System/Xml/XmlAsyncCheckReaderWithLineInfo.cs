namespace System.Xml;

internal class XmlAsyncCheckReaderWithLineInfo : XmlAsyncCheckReader, IList<string>
{
	private readonly IXmlLineInfo readerAsIXmlLineInfo; //Field offset: 0x20

	public virtual int LineNumber
	{
		 get { } //Length: 164
	}

	public virtual int LinePosition
	{
		 get { } //Length: 164
	}

	public XmlAsyncCheckReaderWithLineInfo(XmlReader reader) { }

	public virtual int get_LineNumber() { }

	public virtual int get_LinePosition() { }

	public virtual bool HasLineInfo() { }

}

