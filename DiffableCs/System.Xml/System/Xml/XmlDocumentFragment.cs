namespace System.Xml;

public class XmlDocumentFragment : XmlNode
{
	private XmlLinkedNode lastChild; //Field offset: 0x18

	public override string InnerXml
	{
		 set { } //Length: 140
	}

	internal override bool IsContainer
	{
		 get { } //Length: 8
	}

	internal override XmlLinkedNode LastNode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override string LocalName
	{
		 get { } //Length: 40
	}

	public override string Name
	{
		 get { } //Length: 40
	}

	public override XmlNodeType NodeType
	{
		 get { } //Length: 8
	}

	public override XmlDocument OwnerDocument
	{
		 get { } //Length: 120
	}

	public override XmlNode ParentNode
	{
		 get { } //Length: 8
	}

	internal override XPathNodeType XPNodeType
	{
		 get { } //Length: 8
	}

	protected internal XmlDocumentFragment(XmlDocument ownerDocument) { }

	internal override bool CanInsertAfter(XmlNode newChild, XmlNode refChild) { }

	internal override bool CanInsertBefore(XmlNode newChild, XmlNode refChild) { }

	public override XmlNode CloneNode(bool deep) { }

	internal override bool get_IsContainer() { }

	internal override XmlLinkedNode get_LastNode() { }

	public override string get_LocalName() { }

	public override string get_Name() { }

	public override XmlNodeType get_NodeType() { }

	public override XmlDocument get_OwnerDocument() { }

	public override XmlNode get_ParentNode() { }

	internal override XPathNodeType get_XPNodeType() { }

	internal override bool IsValidChildType(XmlNodeType type) { }

	public override void set_InnerXml(string value) { }

	internal override void set_LastNode(XmlLinkedNode value) { }

	public override void WriteContentTo(XmlWriter w) { }

	public override void WriteTo(XmlWriter w) { }

}

