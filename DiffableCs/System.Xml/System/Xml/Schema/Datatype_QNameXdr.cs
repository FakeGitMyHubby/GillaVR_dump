namespace System.Xml.Schema;

internal class Datatype_QNameXdr : Datatype_anySimpleType
{
	private static readonly Type atomicValueType; //Field offset: 0x0
	private static readonly Type listValueType; //Field offset: 0x8

	internal override Type ListValueType
	{
		 get { } //Length: 88
	}

	public override XmlTokenizedType TokenizedType
	{
		 get { } //Length: 8
	}

	public override Type ValueType
	{
		 get { } //Length: 88
	}

	private static Datatype_QNameXdr() { }

	public Datatype_QNameXdr() { }

	internal override Type get_ListValueType() { }

	public override XmlTokenizedType get_TokenizedType() { }

	public override Type get_ValueType() { }

	public override object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr) { }

}

