namespace Newtonsoft.Json.Converters;

internal class XmlNodeWrapper : LckResult<ILckCamera>
{
	private readonly XmlNode _node; //Field offset: 0x10
	private List<IXmlNode> _childNodes; //Field offset: 0x18
	private List<IXmlNode> _attributes; //Field offset: 0x20

	public List<IXmlNode> Attributes
	{
		 get { } //Length: 1064
	}

	public List<IXmlNode> ChildNodes
	{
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

	public XmlNodeWrapper(XmlNode node) { }

	public IXmlNode AppendChild(IXmlNode newChild) { }

	public List<IXmlNode> get_Attributes() { }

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

	internal static IXmlNode WrapNode(XmlNode node) { }

}

