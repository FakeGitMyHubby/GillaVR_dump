namespace System.Xml.Schema;

public abstract class XmlSchemaExternal : XmlSchemaObject
{
	private string location; //Field offset: 0x38
	private Uri baseUri; //Field offset: 0x40
	private XmlSchema schema; //Field offset: 0x48
	private string id; //Field offset: 0x50
	private XmlAttribute[] moreAttributes; //Field offset: 0x58
	private Compositor compositor; //Field offset: 0x60

	[XmlIgnore]
	internal Uri BaseUri
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal Compositor Compositor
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

	[XmlIgnore]
	public XmlSchema Schema
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	[XmlAttribute("schemaLocation", DataType = "anyURI")]
	public string SchemaLocation
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	protected XmlSchemaExternal() { }

	internal Uri get_BaseUri() { }

	internal Compositor get_Compositor() { }

	public string get_Id() { }

	internal override string get_IdAttribute() { }

	public XmlSchema get_Schema() { }

	public string get_SchemaLocation() { }

	internal void set_BaseUri(Uri value) { }

	internal void set_Compositor(Compositor value) { }

	public void set_Id(string value) { }

	internal override void set_IdAttribute(string value) { }

	public void set_Schema(XmlSchema value) { }

	public void set_SchemaLocation(string value) { }

	internal override void SetUnhandledAttributes(XmlAttribute[] moreAttributes) { }

}

