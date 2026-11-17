namespace System.Runtime.Serialization;

internal class XmlDataNode
{
	private IList<XmlAttribute> xmlAttributes; //Field offset: 0x50
	private IList<XmlNode> xmlChildNodes; //Field offset: 0x58
	private XmlDocument ownerDocument; //Field offset: 0x60

	internal XmlDocument OwnerDocument
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal IList<XmlAttribute> XmlAttributes
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal IList<XmlNode> XmlChildNodes
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal XmlDataNode() { }

	public override void Clear() { }

	internal XmlDocument get_OwnerDocument() { }

	internal IList<XmlAttribute> get_XmlAttributes() { }

	internal IList<XmlNode> get_XmlChildNodes() { }

	internal void set_OwnerDocument(XmlDocument value) { }

	internal void set_XmlAttributes(IList<XmlAttribute> value) { }

	internal void set_XmlChildNodes(IList<XmlNode> value) { }

}

