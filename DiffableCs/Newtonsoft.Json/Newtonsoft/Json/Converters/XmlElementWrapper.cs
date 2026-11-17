namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
internal class XmlElementWrapper : XmlNodeWrapper, T, DefaultComparer<uint>
{
	private readonly XmlElement _element; //Field offset: 0x28

	public bool IsEmpty
	{
		 get { } //Length: 24
	}

	public XmlElementWrapper(XmlElement element) { }

	public bool get_IsEmpty() { }

	public string GetPrefixOfNamespace(string namespaceUri) { }

	public void SetAttributeNode(IXmlNode attribute) { }

}

