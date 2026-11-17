namespace System.Xml.Schema;

internal class Datatype_List : Datatype_anySimpleType
{
	private DatatypeImplementation itemType; //Field offset: 0x38
	private int minListSize; //Field offset: 0x40

	internal override FacetsChecker FacetsChecker
	{
		 get { } //Length: 88
	}

	internal DatatypeImplementation ItemType
	{
		 get { } //Length: 8
	}

	internal override Type ListValueType
	{
		 get { } //Length: 32
	}

	public override XmlTokenizedType TokenizedType
	{
		 get { } //Length: 28
	}

	public override XmlTypeCode TypeCode
	{
		 get { } //Length: 28
	}

	internal override RestrictionFlags ValidRestrictionFlags
	{
		 get { } //Length: 8
	}

	public override Type ValueType
	{
		 get { } //Length: 16
	}

	internal Datatype_List(DatatypeImplementation type, int minListSize) { }

	internal override int Compare(object value1, object value2) { }

	internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	internal override FacetsChecker get_FacetsChecker() { }

	internal DatatypeImplementation get_ItemType() { }

	internal override Type get_ListValueType() { }

	public override XmlTokenizedType get_TokenizedType() { }

	public override XmlTypeCode get_TypeCode() { }

	internal override RestrictionFlags get_ValidRestrictionFlags() { }

	public override Type get_ValueType() { }

	internal override Exception TryParseValue(object value, XmlNameTable nameTable, IXmlNamespaceResolver namespaceResolver, out object typedValue) { }

	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

