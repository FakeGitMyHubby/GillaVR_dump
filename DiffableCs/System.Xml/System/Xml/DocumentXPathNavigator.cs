namespace System.Xml;

internal sealed class DocumentXPathNavigator : XPathNavigator
{
	private XmlDocument document; //Field offset: 0x10
	private XmlNode source; //Field offset: 0x18
	private int attributeIndex; //Field offset: 0x20
	private XmlElement namespaceParent; //Field offset: 0x28

	public override string LocalName
	{
		 get { } //Length: 32
	}

	public override string NamespaceURI
	{
		 get { } //Length: 180
	}

	public override XmlNameTable NameTable
	{
		 get { } //Length: 36
	}

	public override XPathNodeType NodeType
	{
		 get { } //Length: 44
	}

	public override string Prefix
	{
		 get { } //Length: 180
	}

	public override IXmlSchemaInfo SchemaInfo
	{
		 get { } //Length: 32
	}

	public override object UnderlyingObject
	{
		 get { } //Length: 24
	}

	public override string Value
	{
		 get { } //Length: 152
	}

	private string ValueDocument
	{
		 get { } //Length: 72
	}

	private string ValueText
	{
		 get { } //Length: 280
	}

	public DocumentXPathNavigator(XmlDocument document, XmlNode node) { }

	public DocumentXPathNavigator(DocumentXPathNavigator other) { }

	private void CalibrateText() { }

	private static bool CheckAttributePosition(XmlAttribute attribute, out XmlAttributeCollection attributes, int index) { }

	public override XPathNavigator Clone() { }

	public override string get_LocalName() { }

	public override string get_NamespaceURI() { }

	public override XmlNameTable get_NameTable() { }

	public override XPathNodeType get_NodeType() { }

	public override string get_Prefix() { }

	public override IXmlSchemaInfo get_SchemaInfo() { }

	public override object get_UnderlyingObject() { }

	public override string get_Value() { }

	private string get_ValueDocument() { }

	private string get_ValueText() { }

	public override bool IsSamePosition(XPathNavigator other) { }

	public override string LookupNamespace(string prefix) { }

	public override bool MoveToFirstNamespace(XPathNamespaceScope scope) { }

	private static bool MoveToFirstNamespaceGlobal(ref XmlAttributeCollection attributes, ref int index) { }

	private static bool MoveToFirstNamespaceLocal(XmlAttributeCollection attributes, ref int index) { }

	public override bool MoveToNamespace(string name) { }

	public override bool MoveToNextNamespace(XPathNamespaceScope scope) { }

	private static bool MoveToNextNamespaceGlobal(ref XmlAttributeCollection attributes, ref int index) { }

	private static bool MoveToNextNamespaceLocal(XmlAttributeCollection attributes, ref int index) { }

	public override bool MoveToParent() { }

	private XmlNode NextSibling(XmlNode node) { }

	private XmlNode NextSiblingTail(XmlNode node, XmlNode sibling) { }

	private XmlNode ParentNode(XmlNode node) { }

	private XmlNode ParentNodeTail(XmlNode parent) { }

	private bool PathHasDuplicateNamespace(XmlElement top, XmlElement bottom, string localName) { }

	private XmlNode PreviousText(XmlNode node) { }

	private XmlNode PreviousTextTail(XmlNode node, XmlNode text) { }

	private static bool ResetAttributePosition(XmlAttribute attribute, XmlAttributeCollection attributes, out int index) { }

	internal void ResetPosition(XmlNode node) { }

}

