namespace Newtonsoft.Json.Converters;

internal class XObjectWrapper : T
{
	private readonly XObject _xmlObject; //Field offset: 0x10

	public virtual List<IXmlNode> Attributes
	{
		 get { } //Length: 88
	}

	public virtual List<IXmlNode> ChildNodes
	{
		 get { } //Length: 88
	}

	public virtual string LocalName
	{
		 get { } //Length: 8
	}

	public virtual string NamespaceUri
	{
		 get { } //Length: 8
	}

	public virtual XmlNodeType NodeType
	{
		 get { } //Length: 24
	}

	public virtual IXmlNode ParentNode
	{
		 get { } //Length: 8
	}

	public virtual string Value
	{
		 get { } //Length: 8
		 set { } //Length: 56
	}

	public object WrappedNode
	{
		 get { } //Length: 8
	}

	public XObjectWrapper(XObject xmlObject) { }

	public virtual IXmlNode AppendChild(IXmlNode newChild) { }

	public virtual List<IXmlNode> get_Attributes() { }

	public virtual List<IXmlNode> get_ChildNodes() { }

	public virtual string get_LocalName() { }

	public virtual string get_NamespaceUri() { }

	public virtual XmlNodeType get_NodeType() { }

	public virtual IXmlNode get_ParentNode() { }

	public virtual string get_Value() { }

	public object get_WrappedNode() { }

	public virtual void set_Value(string value) { }

}

