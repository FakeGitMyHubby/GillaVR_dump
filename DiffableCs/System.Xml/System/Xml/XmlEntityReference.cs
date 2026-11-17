namespace System.Xml;

public class XmlEntityReference : XmlLinkedNode
{
	private string name; //Field offset: 0x20
	private XmlLinkedNode lastChild; //Field offset: 0x28

	public override string BaseURI
	{
		 get { } //Length: 48
	}

	internal string ChildBaseURI
	{
		 get { } //Length: 156
	}

	internal override bool IsContainer
	{
		 get { } //Length: 8
	}

	public override bool IsReadOnly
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
		 get { } //Length: 8
	}

	public override string Name
	{
		 get { } //Length: 8
	}

	public override XmlNodeType NodeType
	{
		 get { } //Length: 8
	}

	public override string Value
	{
		 get { } //Length: 8
		 set { } //Length: 88
	}

	protected internal XmlEntityReference(string name, XmlDocument doc) { }

	public override XmlNode CloneNode(bool deep) { }

	private string ConstructBaseURI(string baseURI, string systemId) { }

	public override string get_BaseURI() { }

	internal string get_ChildBaseURI() { }

	internal override bool get_IsContainer() { }

	public override bool get_IsReadOnly() { }

	internal override XmlLinkedNode get_LastNode() { }

	public override string get_LocalName() { }

	public override string get_Name() { }

	public override XmlNodeType get_NodeType() { }

	public override string get_Value() { }

	internal override bool IsValidChildType(XmlNodeType type) { }

	internal override void set_LastNode(XmlLinkedNode value) { }

	public override void set_Value(string value) { }

	internal override void SetParent(XmlNode node) { }

	internal override void SetParentForLoad(XmlNode node) { }

	public override void WriteContentTo(XmlWriter w) { }

	public override void WriteTo(XmlWriter w) { }

}

