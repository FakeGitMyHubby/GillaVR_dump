namespace System.Xml.Schema;

public class XmlSchemaSimpleTypeUnion : XmlSchemaSimpleTypeContent
{
	private XmlSchemaObjectCollection baseTypes; //Field offset: 0x50
	private XmlQualifiedName[] memberTypes; //Field offset: 0x58
	private XmlSchemaSimpleType[] baseMemberTypes; //Field offset: 0x60

	public XmlSchemaSimpleType[] BaseMemberTypes
	{
		 get { } //Length: 8
	}

	public XmlSchemaObjectCollection BaseTypes
	{
		 get { } //Length: 8
	}

	public XmlQualifiedName[] MemberTypes
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public XmlSchemaSimpleTypeUnion() { }

	internal override XmlSchemaObject Clone() { }

	public XmlSchemaSimpleType[] get_BaseMemberTypes() { }

	public XmlSchemaObjectCollection get_BaseTypes() { }

	public XmlQualifiedName[] get_MemberTypes() { }

	public void set_MemberTypes(XmlQualifiedName[] value) { }

	internal void SetBaseMemberTypes(XmlSchemaSimpleType[] baseMemberTypes) { }

}

