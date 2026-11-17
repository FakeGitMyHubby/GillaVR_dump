namespace System.Xml.Schema;

public class XmlSchemaAnnotated : XmlSchemaObject
{
	private string id; //Field offset: 0x38
	private XmlSchemaAnnotation annotation; //Field offset: 0x40
	private XmlAttribute[] moreAttributes; //Field offset: 0x48

	[XmlElement("annotation", typeof(XmlSchemaAnnotation))]
	public XmlSchemaAnnotation Annotation
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[XmlAttribute("id", DataType = "ID")]
	public string Id
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[XmlIgnore]
	internal override string IdAttribute
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[XmlAnyAttribute]
	public XmlAttribute[] UnhandledAttributes
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public XmlSchemaAnnotated() { }

	internal override void AddAnnotation(XmlSchemaAnnotation annotation) { }

	public XmlSchemaAnnotation get_Annotation() { }

	public string get_Id() { }

	internal override string get_IdAttribute() { }

	public XmlAttribute[] get_UnhandledAttributes() { }

	public void set_Annotation(XmlSchemaAnnotation value) { }

	public void set_Id(string value) { }

	internal override void set_IdAttribute(string value) { }

	public void set_UnhandledAttributes(XmlAttribute[] value) { }

	internal override void SetUnhandledAttributes(XmlAttribute[] moreAttributes) { }

}

