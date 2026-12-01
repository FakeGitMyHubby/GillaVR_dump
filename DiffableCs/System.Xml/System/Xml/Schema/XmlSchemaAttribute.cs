namespace System.Xml.Schema;

public class XmlSchemaAttribute : XmlSchemaAnnotated
{
	private string defaultValue; //Field offset: 0x50
	private string fixedValue; //Field offset: 0x58
	private string name; //Field offset: 0x60
	private XmlSchemaForm form; //Field offset: 0x68
	private XmlSchemaUse use; //Field offset: 0x6C
	private XmlQualifiedName refName; //Field offset: 0x70
	private XmlQualifiedName typeName; //Field offset: 0x78
	private XmlQualifiedName qualifiedName; //Field offset: 0x80
	private XmlSchemaSimpleType type; //Field offset: 0x88
	private XmlSchemaSimpleType attributeType; //Field offset: 0x90
	private SchemaAttDef attDef; //Field offset: 0x98

	internal SchemaAttDef AttDef
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public XmlSchemaSimpleType AttributeSchemaType
	{
		 get { } //Length: 8
	}

	internal XmlSchemaDatatype Datatype
	{
		 get { } //Length: 24
	}

	public string DefaultValue
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public string FixedValue
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public XmlSchemaForm Form
	{
		 get { } //Length: 8
		 set { } //Length: 8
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

	public XmlQualifiedName RefName
	{
		 get { } //Length: 8
		 set { } //Length: 160
	}

	public XmlSchemaSimpleType SchemaType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public XmlQualifiedName SchemaTypeName
	{
		 get { } //Length: 8
		 set { } //Length: 160
	}

	public XmlSchemaUse Use
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public XmlSchemaAttribute() { }

	internal override XmlSchemaObject Clone() { }

	internal SchemaAttDef get_AttDef() { }

	public XmlSchemaSimpleType get_AttributeSchemaType() { }

	internal XmlSchemaDatatype get_Datatype() { }

	public string get_DefaultValue() { }

	public string get_FixedValue() { }

	public XmlSchemaForm get_Form() { }

	public string get_Name() { }

	internal override string get_NameAttribute() { }

	public XmlQualifiedName get_QualifiedName() { }

	public XmlQualifiedName get_RefName() { }

	public XmlSchemaSimpleType get_SchemaType() { }

	public XmlQualifiedName get_SchemaTypeName() { }

	public XmlSchemaUse get_Use() { }

	internal void set_AttDef(SchemaAttDef value) { }

	public void set_DefaultValue(string value) { }

	public void set_FixedValue(string value) { }

	public void set_Form(XmlSchemaForm value) { }

	public void set_Name(string value) { }

	internal override void set_NameAttribute(string value) { }

	public void set_RefName(XmlQualifiedName value) { }

	public void set_SchemaType(XmlSchemaSimpleType value) { }

	public void set_SchemaTypeName(XmlQualifiedName value) { }

	public void set_Use(XmlSchemaUse value) { }

	internal void SetAttributeType(XmlSchemaSimpleType value) { }

	internal void SetQualifiedName(XmlQualifiedName value) { }

}

