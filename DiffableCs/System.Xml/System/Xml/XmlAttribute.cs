namespace System.Xml;

public class XmlAttribute : XmlNode
{
	private XmlName name; //Field offset: 0x18
	private XmlLinkedNode lastChild; //Field offset: 0x20

	public override string BaseURI
	{
		 get { } //Length: 104
	}

	public override string InnerText
	{
		 set { } //Length: 88
	}

	public override string InnerXml
	{
		 set { } //Length: 140
	}

	internal override bool IsContainer
	{
		 get { } //Length: 8
	}

	internal bool IsNamespace
	{
		 get { } //Length: 44
	}

	internal override XmlLinkedNode LastNode
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override string LocalName
	{
		 get { } //Length: 24
	}

	internal int LocalNameHash
	{
		 get { } //Length: 24
	}

	public override string Name
	{
		 get { } //Length: 20
	}

	public override string NamespaceURI
	{
		 get { } //Length: 24
	}

	public override XmlNodeType NodeType
	{
		 get { } //Length: 8
	}

	public override XmlDocument OwnerDocument
	{
		 get { } //Length: 24
	}

	public virtual XmlElement OwnerElement
	{
		 get { } //Length: 124
	}

	public override XmlNode ParentNode
	{
		 get { } //Length: 8
	}

	public override string Prefix
	{
		 get { } //Length: 24
		 set { } //Length: 168
	}

	public override IXmlSchemaInfo SchemaInfo
	{
		 get { } //Length: 8
	}

	public virtual bool Specified
	{
		 get { } //Length: 8
	}

	public override string Value
	{
		 get { } //Length: 16
		 set { } //Length: 16
	}

	internal override string XmlLang
	{
		 get { } //Length: 104
	}

	internal XmlName XmlName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal override XmlSpace XmlSpace
	{
		 get { } //Length: 84
	}

	internal override string XPLocalName
	{
		 get { } //Length: 148
	}

	internal override XPathNodeType XPNodeType
	{
		 get { } //Length: 28
	}

	internal XmlAttribute(XmlName name, XmlDocument doc) { }

	protected internal XmlAttribute(string prefix, string localName, string namespaceURI, XmlDocument doc) { }

	public override XmlNode AppendChild(XmlNode newChild) { }

	internal override XmlNode AppendChildForLoad(XmlNode newChild, XmlDocument doc) { }

	public override XmlNode CloneNode(bool deep) { }

	public override string get_BaseURI() { }

	internal override bool get_IsContainer() { }

	internal bool get_IsNamespace() { }

	internal override XmlLinkedNode get_LastNode() { }

	public override string get_LocalName() { }

	internal int get_LocalNameHash() { }

	public override string get_Name() { }

	public override string get_NamespaceURI() { }

	public override XmlNodeType get_NodeType() { }

	public override XmlDocument get_OwnerDocument() { }

	public virtual XmlElement get_OwnerElement() { }

	public override XmlNode get_ParentNode() { }

	public override string get_Prefix() { }

	public override IXmlSchemaInfo get_SchemaInfo() { }

	public virtual bool get_Specified() { }

	public override string get_Value() { }

	internal override string get_XmlLang() { }

	internal XmlName get_XmlName() { }

	internal override XmlSpace get_XmlSpace() { }

	internal override string get_XPLocalName() { }

	internal override XPathNodeType get_XPNodeType() { }

	public override XmlNode InsertAfter(XmlNode newChild, XmlNode refChild) { }

	public override XmlNode InsertBefore(XmlNode newChild, XmlNode refChild) { }

	internal override bool IsValidChildType(XmlNodeType type) { }

	internal bool PrepareOwnerElementInElementIdAttrMap() { }

	public override XmlNode PrependChild(XmlNode newChild) { }

	public override XmlNode RemoveChild(XmlNode oldChild) { }

	internal void ResetOwnerElementInElementIdAttrMap(string oldInnerText) { }

	public override void set_InnerText(string value) { }

	public override void set_InnerXml(string value) { }

	internal override void set_LastNode(XmlLinkedNode value) { }

	public override void set_Prefix(string value) { }

	public override void set_Value(string value) { }

	internal void set_XmlName(XmlName value) { }

	internal override void SetParent(XmlNode node) { }

	public override void WriteContentTo(XmlWriter w) { }

	public override void WriteTo(XmlWriter w) { }

}

