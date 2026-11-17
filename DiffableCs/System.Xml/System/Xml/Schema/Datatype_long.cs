namespace System.Xml.Schema;

internal class Datatype_long : Datatype_integer
{
	private static readonly Type atomicValueType; //Field offset: 0x0
	private static readonly Type listValueType; //Field offset: 0x8
	private static readonly FacetsChecker numeric10FacetsChecker; //Field offset: 0x10

	internal override FacetsChecker FacetsChecker
	{
		 get { } //Length: 88
	}

	internal override bool HasValueFacets
	{
		 get { } //Length: 8
	}

	internal override Type ListValueType
	{
		 get { } //Length: 88
	}

	public override XmlTypeCode TypeCode
	{
		 get { } //Length: 8
	}

	public override Type ValueType
	{
		 get { } //Length: 88
	}

	private static Datatype_long() { }

	public Datatype_long() { }

	internal override int Compare(object value1, object value2) { }

	internal override FacetsChecker get_FacetsChecker() { }

	internal override bool get_HasValueFacets() { }

	internal override Type get_ListValueType() { }

	public override XmlTypeCode get_TypeCode() { }

	public override Type get_ValueType() { }

	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

