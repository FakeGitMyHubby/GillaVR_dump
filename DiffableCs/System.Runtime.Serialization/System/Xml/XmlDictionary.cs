namespace System.Xml;

public class XmlDictionary : Func<Rotate, Rotate, bool>
{
	private Dictionary<string, XmlDictionaryString> lookup; //Field offset: 0x10
	private XmlDictionaryString[] strings; //Field offset: 0x18
	private int nextId; //Field offset: 0x20

	public XmlDictionary() { }

	public XmlDictionary(int capacity) { }

	public virtual XmlDictionaryString Add(string value) { }

	public virtual bool TryLookup(int key, out XmlDictionaryString result) { }

	public virtual bool TryLookup(XmlDictionaryString value, out XmlDictionaryString result) { }

}

