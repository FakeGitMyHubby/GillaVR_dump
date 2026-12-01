namespace System.Xml.Schema;

public class XmlSchemaIdentityConstraint : XmlSchemaAnnotated
{
	private string name; //Field offset: 0x50
	private XmlSchemaXPath selector; //Field offset: 0x58
	private XmlSchemaObjectCollection fields; //Field offset: 0x60
	private XmlQualifiedName qualifiedName; //Field offset: 0x68
	private CompiledIdentityConstraint compiledConstraint; //Field offset: 0x70

	internal CompiledIdentityConstraint CompiledConstraint
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public XmlSchemaObjectCollection Fields
	{
		 get { } //Length: 8
	}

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

	public XmlQualifiedName QualifiedName
	{
		 get { } //Length: 8
	}

	public XmlSchemaXPath Selector
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public XmlSchemaIdentityConstraint() { }

	internal CompiledIdentityConstraint get_CompiledConstraint() { }

	public XmlSchemaObjectCollection get_Fields() { }

	public string get_Name() { }

	internal override string get_NameAttribute() { }

	public XmlQualifiedName get_QualifiedName() { }

	public XmlSchemaXPath get_Selector() { }

	internal void set_CompiledConstraint(CompiledIdentityConstraint value) { }

	public void set_Name(string value) { }

	internal override void set_NameAttribute(string value) { }

	public void set_Selector(XmlSchemaXPath value) { }

	internal void SetQualifiedName(XmlQualifiedName value) { }

}

