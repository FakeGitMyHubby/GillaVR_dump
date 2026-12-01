namespace System.Xml.Linq;

public class XDocument : XContainer
{
	private XDeclaration _declaration; //Field offset: 0x30

	public XDeclaration Declaration
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public override XmlNodeType NodeType
	{
		 get { } //Length: 8
	}

	public XElement Root
	{
		 get { } //Length: 72
	}

	public XDocument() { }

	public XDocument(XDocument other) { }

	internal override void AddAttribute(XAttribute a) { }

	internal override void AddAttributeSkipNotify(XAttribute a) { }

	internal override XNode CloneNode() { }

	public XDeclaration get_Declaration() { }

	public override XmlNodeType get_NodeType() { }

	public XElement get_Root() { }

	private TEventType GetFirstNode() { }

	internal static bool IsWhitespace(string s) { }

	public void set_Declaration(XDeclaration value) { }

	private void ValidateDocument(XNode previous, XmlNodeType allowBefore, XmlNodeType allowAfter) { }

	internal override void ValidateNode(XNode node, XNode previous) { }

	internal override void ValidateString(string s) { }

	public override void WriteTo(XmlWriter writer) { }

}

