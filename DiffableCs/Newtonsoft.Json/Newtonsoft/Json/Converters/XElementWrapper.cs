namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
internal class XElementWrapper : XContainerWrapper, T, DelegateProperty<KeyValuePair<TKey, TValue>, TKey>
{
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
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

	[Nullable(2)]
	public override string LocalName
	{
		[NullableContext(2)]
		 get { } //Length: 36
	}

	[Nullable(2)]
	public override string NamespaceUri
	{
		[NullableContext(2)]
		 get { } //Length: 36
	}

	[Nullable(2)]
	public override string Value
	{
		[NullableContext(2)]
		 get { } //Length: 28
		[NullableContext(2)]
		 set { } //Length: 60
	}

	public XElementWrapper(XElement element) { }

	public override IXmlNode AppendChild(IXmlNode newChild) { }

	public override List<IXmlNode> get_Attributes() { }

	private XElement get_Element() { }

	public bool get_IsEmpty() { }

	[NullableContext(2)]
	public override string get_LocalName() { }

	[NullableContext(2)]
	public override string get_NamespaceUri() { }

	[NullableContext(2)]
	public override string get_Value() { }

	public string GetPrefixOfNamespace(string namespaceUri) { }

	private bool HasImplicitNamespaceAttribute(string namespaceUri) { }

	[NullableContext(2)]
	public override void set_Value(string value) { }

	public void SetAttributeNode(IXmlNode attribute) { }

}

