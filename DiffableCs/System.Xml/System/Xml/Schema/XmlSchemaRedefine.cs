namespace System.Xml.Schema;

public class XmlSchemaRedefine : XmlSchemaExternal
{
	private XmlSchemaObjectCollection items; //Field offset: 0x68
	private XmlSchemaObjectTable attributeGroups; //Field offset: 0x70
	private XmlSchemaObjectTable types; //Field offset: 0x78
	private XmlSchemaObjectTable groups; //Field offset: 0x80

	public XmlSchemaObjectTable AttributeGroups
	{
		 get { } //Length: 8
	}

	public XmlSchemaObjectTable Groups
	{
		 get { } //Length: 8
	}

	public XmlSchemaObjectCollection Items
	{
		 get { } //Length: 8
	}

	public XmlSchemaObjectTable SchemaTypes
	{
		 get { } //Length: 8
	}

	public XmlSchemaRedefine() { }

	internal override void AddAnnotation(XmlSchemaAnnotation annotation) { }

	public XmlSchemaObjectTable get_AttributeGroups() { }

	public XmlSchemaObjectTable get_Groups() { }

	public XmlSchemaObjectCollection get_Items() { }

	public XmlSchemaObjectTable get_SchemaTypes() { }

}

