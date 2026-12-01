namespace System.Xml.Schema;

public class XmlSchemaSimpleTypeRestriction : XmlSchemaSimpleTypeContent
{
	private XmlQualifiedName baseTypeName; //Field offset: 0x50
	private XmlSchemaSimpleType baseType; //Field offset: 0x58
	private XmlSchemaObjectCollection facets; //Field offset: 0x60

	public XmlSchemaSimpleType BaseType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public XmlQualifiedName BaseTypeName
	{
		 get { } //Length: 8
		 set { } //Length: 160
	}

	public XmlSchemaObjectCollection Facets
	{
		 get { } //Length: 8
	}

	public XmlSchemaSimpleTypeRestriction() { }

	internal override XmlSchemaObject Clone() { }

	public XmlSchemaSimpleType get_BaseType() { }

	public XmlQualifiedName get_BaseTypeName() { }

	public XmlSchemaObjectCollection get_Facets() { }

	public void set_BaseType(XmlSchemaSimpleType value) { }

	public void set_BaseTypeName(XmlQualifiedName value) { }

}

