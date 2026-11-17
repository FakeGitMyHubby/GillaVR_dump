namespace System.Xml.Schema;

internal class Datatype_union : Datatype_anySimpleType
{
	private static readonly Type atomicValueType; //Field offset: 0x0
	private static readonly Type listValueType; //Field offset: 0x8
	private XmlSchemaSimpleType[] types; //Field offset: 0x38

	internal XmlSchemaSimpleType[] BaseMemberTypes
	{
		 get { } //Length: 8
	}

	internal override FacetsChecker FacetsChecker
	{
		 get { } //Length: 88
	}

	internal override Type ListValueType
	{
		 get { } //Length: 88
	}

	public override XmlTypeCode TypeCode
	{
		 get { } //Length: 8
	}

	internal override RestrictionFlags ValidRestrictionFlags
	{
		 get { } //Length: 8
	}

	public override Type ValueType
	{
		 get { } //Length: 88
	}

	private static Datatype_union() { }

	internal Datatype_union(XmlSchemaSimpleType[] types) { }

	internal override int Compare(object value1, object value2) { }

	internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType) { }

	internal XmlSchemaSimpleType[] get_BaseMemberTypes() { }

	internal override FacetsChecker get_FacetsChecker() { }

	internal override Type get_ListValueType() { }

	public override XmlTypeCode get_TypeCode() { }

	internal override RestrictionFlags get_ValidRestrictionFlags() { }

	public override Type get_ValueType() { }

	internal bool HasAtomicMembers() { }

	internal bool IsUnionBaseOf(DatatypeImplementation derivedType) { }

	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

	internal override Exception TryParseValue(object value, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

