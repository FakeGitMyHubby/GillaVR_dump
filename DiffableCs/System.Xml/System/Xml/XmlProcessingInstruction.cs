namespace System.Xml;

public class XmlProcessingInstruction : XmlLinkedNode
{
	private string target; //Field offset: 0x20
	private string data; //Field offset: 0x28

	public string Data
	{
		 set { } //Length: 196
	}

	public override string InnerText
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	public override string LocalName
	{
		 get { } //Length: 12
	}

	public override string Name
	{
		 get { } //Length: 36
	}

	public override XmlNodeType NodeType
	{
		 get { } //Length: 8
	}

	public override string Value
	{
		 get { } //Length: 8
		 set { } //Length: 4
	}

	internal override string XPLocalName
	{
		 get { } //Length: 12
	}

	internal override XPathNodeType XPNodeType
	{
		 get { } //Length: 8
	}

	protected internal XmlProcessingInstruction(string target, string data, XmlDocument doc) { }

	public override XmlNode CloneNode(bool deep) { }

	public override string get_InnerText() { }

	public override string get_LocalName() { }

	public override string get_Name() { }

	public override XmlNodeType get_NodeType() { }

	public override string get_Value() { }

	internal override string get_XPLocalName() { }

	internal override XPathNodeType get_XPNodeType() { }

	public void set_Data(string value) { }

	public override void set_InnerText(string value) { }

	public override void set_Value(string value) { }

	public override void WriteContentTo(XmlWriter w) { }

	public override void WriteTo(XmlWriter w) { }

}

