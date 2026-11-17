namespace System.Xml.Schema;

internal class Datatype_NCName : Datatype_Name
{

	public override XmlTypeCode TypeCode
	{
		 get { } //Length: 8
	}

	public Datatype_NCName() { }

	public override XmlTypeCode get_TypeCode() { }

	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

