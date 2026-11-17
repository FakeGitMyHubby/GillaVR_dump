namespace System.Xml;

internal sealed class XmlNameEx : XmlName
{
	private byte flags; //Field offset: 0x48
	private XmlSchemaSimpleType memberType; //Field offset: 0x50
	private XmlSchemaType schemaType; //Field offset: 0x58
	private object decl; //Field offset: 0x60

	public override bool IsDefault
	{
		 get { } //Length: 12
	}

	public override bool IsNil
	{
		 get { } //Length: 12
	}

	public override XmlSchemaSimpleType MemberType
	{
		 get { } //Length: 8
	}

	public override XmlSchemaAttribute SchemaAttribute
	{
		 get { } //Length: 124
	}

	public override XmlSchemaElement SchemaElement
	{
		 get { } //Length: 124
	}

	public override XmlSchemaType SchemaType
	{
		 get { } //Length: 8
	}

	public override XmlSchemaValidity Validity
	{
		 get { } //Length: 44
	}

	internal XmlNameEx(string prefix, string localName, string ns, int hashCode, XmlDocument ownerDoc, XmlName next, IXmlSchemaInfo schemaInfo) { }

	public override bool Equals(IXmlSchemaInfo schemaInfo) { }

	public override bool get_IsDefault() { }

	public override bool get_IsNil() { }

	public override XmlSchemaSimpleType get_MemberType() { }

	public override XmlSchemaAttribute get_SchemaAttribute() { }

	public override XmlSchemaElement get_SchemaElement() { }

	public override XmlSchemaType get_SchemaType() { }

	public override XmlSchemaValidity get_Validity() { }

	public void SetIsDefault(bool value) { }

	public void SetIsNil(bool value) { }

	public void SetValidity(XmlSchemaValidity value) { }

}

