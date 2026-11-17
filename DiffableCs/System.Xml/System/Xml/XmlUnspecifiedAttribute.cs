namespace System.Xml;

internal class XmlUnspecifiedAttribute : XmlAttribute
{
	private bool fSpecified; //Field offset: 0x28

	public override string InnerText
	{
		 set { } //Length: 32
	}

	public override bool Specified
	{
		 get { } //Length: 8
	}

	protected internal XmlUnspecifiedAttribute(string prefix, string localName, string namespaceURI, XmlDocument doc) { }

	public override XmlNode AppendChild(XmlNode newChild) { }

	public override XmlNode CloneNode(bool deep) { }

	public override bool get_Specified() { }

	public override XmlNode InsertAfter(XmlNode newChild, XmlNode refChild) { }

	public override XmlNode InsertBefore(XmlNode newChild, XmlNode refChild) { }

	public override XmlNode RemoveChild(XmlNode oldChild) { }

	public override void set_InnerText(string value) { }

	internal void SetSpecified(bool f) { }

	public override void WriteTo(XmlWriter w) { }

}

