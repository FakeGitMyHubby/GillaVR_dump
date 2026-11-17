namespace System.Runtime.Serialization;

internal delegate XmlFormatClassReaderDelegate
{

	public XmlFormatClassReaderDelegate(object object, nint method) { }

	public virtual object Invoke(XmlReaderDelegator xmlReader, XmlObjectSerializerReadContext context, XmlDictionaryString[] memberNames, XmlDictionaryString[] memberNamespaces) { }

}

