namespace System.Xml;

public class XmlNotation : XmlNode
{
	private string publicId; //Field offset: 0x18
	private string systemId; //Field offset: 0x20
	private string name; //Field offset: 0x28

	public override string InnerXml
	{
		 set { } //Length: 88
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 8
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

	internal XmlNotation(string name, string publicId, string systemId, XmlDocument doc) { }

	public override XmlNode CloneNode(bool deep) { }

	public override bool get_IsReadOnly() { }

	public override string get_LocalName() { }

	public override string get_Name() { }

	public override XmlNodeType get_NodeType() { }

	public override void set_InnerXml(string value) { }

	public override void WriteContentTo(XmlWriter w) { }

	public override void WriteTo(XmlWriter w) { }

}

