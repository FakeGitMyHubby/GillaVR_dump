namespace Newtonsoft.Json.Converters;

internal class XElementWrapper : XContainerWrapper, LckResult<RecordingData>, T
{
	private List<IXmlNode> _attributes; //Field offset: 0x20

	public override List<IXmlNode> Attributes
	{
		 get { } //Length: 1392
	}

	private XElement Element
	{
		 get { } //Length: 120
	}

	public bool IsEmpty
	{
		 get { } //Length: 28
	}

	public override string LocalName
	{
		 get { } //Length: 36
	}

	public override string NamespaceUri
	{
		 get { } //Length: 36
	}

	public override string Value
	{
		 get { } //Length: 28
		 set { } //Length: 60
	}

	public XElementWrapper(XElement element) { }

	public override IXmlNode AppendChild(IXmlNode newChild) { }

	public override List<IXmlNode> get_Attributes() { }

	private XElement get_Element() { }

	public bool get_IsEmpty() { }

	public override string get_LocalName() { }

	public override string get_NamespaceUri() { }

	public override string get_Value() { }

	public string GetPrefixOfNamespace(string namespaceUri) { }

	private bool HasImplicitNamespaceAttribute(string namespaceUri) { }

	public override void set_Value(string value) { }

	public void SetAttributeNode(IXmlNode attribute) { }

}

