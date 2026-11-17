namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(2)]
internal class XmlNodeWrapper : T
{
	[Nullable(1)]
	private readonly XmlNode _node; //Field offset: 0x10
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<IXmlNode> _childNodes; //Field offset: 0x18
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private List<IXmlNode> _attributes; //Field offset: 0x20

	[Nullable(1)]
	public List<IXmlNode> Attributes
	{
		[NullableContext(1)]
		 get { } //Length: 1064
	}

	[Nullable(1)]
	public List<IXmlNode> ChildNodes
	{
		[NullableContext(1)]
		 get { } //Length: 1072
	}

	private bool HasAttributes
	{
		 get { } //Length: 176
	}

	protected virtual bool HasChildNodes
	{
		 get { } //Length: 32
	}

	public virtual string LocalName
	{
		 get { } //Length: 32
	}

	public string NamespaceUri
	{
		 get { } //Length: 32
	}

	public XmlNodeType NodeType
	{
		 get { } //Length: 28
	}

	public IXmlNode ParentNode
	{
		 get { } //Length: 168
	}

	public string Value
	{
		 get { } //Length: 28
		 set { } //Length: 28
	}

	public object WrappedNode
	{
		 get { } //Length: 8
	}

	[NullableContext(1)]
	public XmlNodeWrapper(XmlNode node) { }

	[NullableContext(1)]
	public IXmlNode AppendChild(IXmlNode newChild) { }

	[NullableContext(1)]
	public List<IXmlNode> get_Attributes() { }

	[NullableContext(1)]
	public List<IXmlNode> get_ChildNodes() { }

	private bool get_HasAttributes() { }

	protected virtual bool get_HasChildNodes() { }

	public virtual string get_LocalName() { }

	public string get_NamespaceUri() { }

	public XmlNodeType get_NodeType() { }

	public IXmlNode get_ParentNode() { }

	public string get_Value() { }

	public object get_WrappedNode() { }

	public void set_Value(string value) { }

	[NullableContext(1)]
	internal static IXmlNode WrapNode(XmlNode node) { }

}

