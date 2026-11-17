namespace System.Xml.Schema;

internal class Datatype_fixed : Datatype_decimal
{

	public Datatype_fixed() { }

	public override object ParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr) { }

	internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue) { }

}

