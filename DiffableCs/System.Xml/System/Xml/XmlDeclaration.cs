namespace System.Xml;

public class XmlDeclaration : XmlLinkedNode
{
	private string version; //Field offset: 0x20
	private string encoding; //Field offset: 0x28
	private string standalone; //Field offset: 0x30

	public string Encoding
	{
		 get { } //Length: 8
		 set { } //Length: 44
	}

	public override string InnerText
	{
		 get { } //Length: 372
		 set { } //Length: 440
	}

	public override string LocalName
	{
		 get { } //Length: 12
	}

	public override string Name
	{
		 get { } //Length: 64
	}

	public override XmlNodeType NodeType
	{
		 get { } //Length: 8
	}

	public string Standalone
	{
		 get { } //Length: 8
		 set { } //Length: 324
	}

	public override string Value
	{
		 get { } //Length: 16
		 set { } //Length: 16
	}

	public string Version
	{
		 get { } //Length: 8
		internal set { } //Length: 8
	}

	protected internal XmlDeclaration(string version, string encoding, string standalone, XmlDocument doc) { }

	public override XmlNode CloneNode(bool deep) { }

	public string get_Encoding() { }

	public override string get_InnerText() { }

	public override string get_LocalName() { }

	public override string get_Name() { }

	public override XmlNodeType get_NodeType() { }

	public string get_Standalone() { }

	public override string get_Value() { }

	public string get_Version() { }

	private bool IsValidXmlVersion(string ver) { }

	public void set_Encoding(string value) { }

	public override void set_InnerText(string value) { }

	public void set_Standalone(string value) { }

	public override void set_Value(string value) { }

	internal void set_Version(string value) { }

	public override void WriteContentTo(XmlWriter w) { }

	public override void WriteTo(XmlWriter w) { }

}

