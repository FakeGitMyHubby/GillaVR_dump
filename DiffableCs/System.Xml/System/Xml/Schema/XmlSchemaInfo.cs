namespace System.Xml.Schema;

public class XmlSchemaInfo : Action<DeletePlayerCustomPropertiesResult>
{
	private bool isDefault; //Field offset: 0x10
	private bool isNil; //Field offset: 0x11
	private XmlSchemaElement schemaElement; //Field offset: 0x18
	private XmlSchemaAttribute schemaAttribute; //Field offset: 0x20
	private XmlSchemaType schemaType; //Field offset: 0x28
	private XmlSchemaSimpleType memberType; //Field offset: 0x30
	private XmlSchemaValidity validity; //Field offset: 0x38
	private XmlSchemaContentType contentType; //Field offset: 0x3C

	public XmlSchemaContentType ContentType
	{
		 get { } //Length: 8
	}

	internal bool HasDefaultValue
	{
		 get { } //Length: 48
	}

	public bool IsDefault
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public bool IsNil
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal bool IsUnionType
	{
		 get { } //Length: 56
	}

	public XmlSchemaSimpleType MemberType
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	public XmlSchemaAttribute SchemaAttribute
	{
		 get { } //Length: 8
		 set { } //Length: 64
	}

	public XmlSchemaElement SchemaElement
	{
		 get { } //Length: 8
		 set { } //Length: 64
	}

	public XmlSchemaType SchemaType
	{
		 get { } //Length: 8
		 set { } //Length: 64
	}

	public XmlSchemaValidity Validity
	{
		 get { } //Length: 8
		 set { } //Length: 8
	}

	internal XmlSchemaType XmlType
	{
		 get { } //Length: 28
	}

	public XmlSchemaInfo() { }

	internal XmlSchemaInfo(XmlSchemaValidity validity) { }

	internal void Clear() { }

	public XmlSchemaContentType get_ContentType() { }

	internal bool get_HasDefaultValue() { }

	public bool get_IsDefault() { }

	public bool get_IsNil() { }

	internal bool get_IsUnionType() { }

	public XmlSchemaSimpleType get_MemberType() { }

	public XmlSchemaAttribute get_SchemaAttribute() { }

	public XmlSchemaElement get_SchemaElement() { }

	public XmlSchemaType get_SchemaType() { }

	public XmlSchemaValidity get_Validity() { }

	internal XmlSchemaType get_XmlType() { }

	public void set_IsDefault(bool value) { }

	public void set_IsNil(bool value) { }

	public void set_MemberType(XmlSchemaSimpleType value) { }

	public void set_SchemaAttribute(XmlSchemaAttribute value) { }

	public void set_SchemaElement(XmlSchemaElement value) { }

	public void set_SchemaType(XmlSchemaType value) { }

	public void set_Validity(XmlSchemaValidity value) { }

}

