namespace System.Xml.Schema;

public class XmlSchemaNotation : XmlSchemaAnnotated
{
	private string name; //Field offset: 0x50
	private string publicId; //Field offset: 0x58
	private string systemId; //Field offset: 0x60
	private XmlQualifiedName qname; //Field offset: 0x68

	public string Name
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal override string NameAttribute
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string Public
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal XmlQualifiedName QualifiedName
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string System
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public XmlSchemaNotation() { }

	public string get_Name() { }

	internal override string get_NameAttribute() { }

	public string get_Public() { }

	internal XmlQualifiedName get_QualifiedName() { }

	public string get_System() { }

	public void set_Name(string value) { }

	internal override void set_NameAttribute(string value) { }

	public void set_Public(string value) { }

	internal void set_QualifiedName(XmlQualifiedName value) { }

	public void set_System(string value) { }

}

