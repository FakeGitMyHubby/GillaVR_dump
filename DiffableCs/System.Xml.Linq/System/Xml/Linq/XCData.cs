namespace System.Xml.Linq;

public class XCData : XText
{

	public override XmlNodeType NodeType
	{
		 get { } //Length: 8
	}

	public XCData(string value) { }

	public XCData(XCData other) { }

	internal override XNode CloneNode() { }

	public override XmlNodeType get_NodeType() { }

	public override void WriteTo(XmlWriter writer) { }

}

