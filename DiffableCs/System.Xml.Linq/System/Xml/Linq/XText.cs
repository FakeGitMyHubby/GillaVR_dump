namespace System.Xml.Linq;

public class XText : XNode
{
	internal string text; //Field offset: 0x28

	public override XmlNodeType NodeType
	{
		 get { } //Length: 8
	}

	public string Value
	{
		 get { } //Length: 8
		 set { } //Length: 268
	}

	public XText(string value) { }

	public XText(XText other) { }

	internal override void AppendText(StringBuilder sb) { }

	internal override XNode CloneNode() { }

	public override XmlNodeType get_NodeType() { }

	public string get_Value() { }

	public void set_Value(string value) { }

	public override void WriteTo(XmlWriter writer) { }

}

