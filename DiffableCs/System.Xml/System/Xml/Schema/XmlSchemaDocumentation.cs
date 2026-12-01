namespace System.Xml.Schema;

public class XmlSchemaDocumentation : XmlSchemaObject
{
	private static XmlSchemaSimpleType languageType; //Field offset: 0x0
	private string source; //Field offset: 0x38
	private string language; //Field offset: 0x40
	private XmlNode[] markup; //Field offset: 0x48

	public string Language
	{
		 set { } //Length: 212
	}

	public XmlNode[] Markup
	{
		 set { } //Length: 8
	}

	public string Source
	{
		 set { } //Length: 8
	}

	private static XmlSchemaDocumentation() { }

	public XmlSchemaDocumentation() { }

	public void set_Language(string value) { }

	public void set_Markup(XmlNode[] value) { }

	public void set_Source(string value) { }

}

