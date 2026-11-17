namespace System.Xml;

public class XmlText : XmlCharacterData
{

	internal override bool IsText
	{
		 get { } //Length: 8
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

	public override XmlNode ParentNode
	{
		 get { } //Length: 132
	}

	public override XmlNode PreviousText
	{
		 get { } //Length: 60
	}

	public override string Value
	{
		 get { } //Length: 16
		 set { } //Length: 200
	}

	internal override XPathNodeType XPNodeType
	{
		 get { } //Length: 8
	}

	internal XmlText(string strData) { }

	protected internal XmlText(string strData, XmlDocument doc) { }

	public override XmlNode CloneNode(bool deep) { }

	internal override bool get_IsText() { }

	public override string get_LocalName() { }

	public override string get_Name() { }

	public override XmlNodeType get_NodeType() { }

	public override XmlNode get_ParentNode() { }

	public override XmlNode get_PreviousText() { }

	public override string get_Value() { }

	internal override XPathNodeType get_XPNodeType() { }

	public override void set_Value(string value) { }

	public override void WriteContentTo(XmlWriter w) { }

	public override void WriteTo(XmlWriter w) { }

}

