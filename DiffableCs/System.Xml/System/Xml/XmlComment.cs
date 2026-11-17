namespace System.Xml;

public class XmlComment : XmlCharacterData
{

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

	internal override XPathNodeType XPNodeType
	{
		 get { } //Length: 8
	}

	protected internal XmlComment(string comment, XmlDocument doc) { }

	public override XmlNode CloneNode(bool deep) { }

	public override string get_LocalName() { }

	public override string get_Name() { }

	public override XmlNodeType get_NodeType() { }

	internal override XPathNodeType get_XPNodeType() { }

	public override void WriteContentTo(XmlWriter w) { }

	public override void WriteTo(XmlWriter w) { }

}

