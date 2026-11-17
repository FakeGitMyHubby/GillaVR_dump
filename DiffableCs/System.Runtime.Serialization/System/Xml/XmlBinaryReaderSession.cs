namespace System.Xml;

public class XmlBinaryReaderSession : Func<Rotate, Rotate, bool>
{
	private XmlDictionaryString[] strings; //Field offset: 0x10
	private Dictionary<int, XmlDictionaryString> stringDict; //Field offset: 0x18

	public bool TryLookup(int key, out XmlDictionaryString result) { }

	public bool TryLookup(XmlDictionaryString value, out XmlDictionaryString result) { }

}

