namespace System.Xml.Schema;

public class XmlSchemaAppInfo : XmlSchemaObject
{
	private string source; //Field offset: 0x38
	private XmlNode[] markup; //Field offset: 0x40

	public XmlNode[] Markup
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Source
	{
		 set { } //Length: 8
	}

	public XmlSchemaAppInfo() { }

	public XmlNode[] get_Markup() { }

	public void set_Markup(XmlNode[] value) { }

	public void set_Source(string value) { }

}

