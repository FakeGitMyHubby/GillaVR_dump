namespace System.Xml.Schema;

internal class Datatype_uuid : Datatype_anySimpleType
{
	private static readonly Type atomicValueType; //Field offset: 0x0
	private static readonly Type listValueType; //Field offset: 0x8

	internal override Type ListValueType
	{
		 get { } //Length: 88
	}

	internal override RestrictionFlags ValidRestrictionFlags
	{
		 get { } //Length: 8
	}

	public override Type ValueType
	{
		 get { } //Length: 88
	}

	private static Datatype_uuid() { }

	public Datatype_uuid() { }

	internal override int Compare(object value1, object value2) { }

	internal override Type get_ListValueType() { }

	internal override RestrictionFlags get_ValidRestrictionFlags() { }

	public override Type get_ValueType() { }

	public override object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr) { }

	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

