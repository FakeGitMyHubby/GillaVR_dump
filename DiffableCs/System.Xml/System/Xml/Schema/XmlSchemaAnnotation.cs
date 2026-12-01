namespace System.Xml.Schema;

public class XmlSchemaAnnotation : XmlSchemaObject
{
	private string id; //Field offset: 0x38
	private XmlSchemaObjectCollection items; //Field offset: 0x40
	private XmlAttribute[] moreAttributes; //Field offset: 0x48

	public string Id
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal override string IdAttribute
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public XmlSchemaObjectCollection Items
	{
		 get { } //Length: 8
	}

	public XmlSchemaAnnotation() { }

	public string get_Id() { }

	internal override string get_IdAttribute() { }

	public XmlSchemaObjectCollection get_Items() { }

	public void set_Id(string value) { }

	internal override void set_IdAttribute(string value) { }

	internal override void SetUnhandledAttributes(XmlAttribute[] moreAttributes) { }

}

