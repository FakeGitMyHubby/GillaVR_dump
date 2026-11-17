namespace System.Xml;

public delegate OnXmlDictionaryReaderClose
{

	public OnXmlDictionaryReaderClose(object object, nint method) { }

	public virtual void Invoke(XmlDictionaryReader reader) { }

}

