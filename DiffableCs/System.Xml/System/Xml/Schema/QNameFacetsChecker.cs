namespace System.Xml.Schema;

internal class QNameFacetsChecker : FacetsChecker
{

	public QNameFacetsChecker() { }

	internal override Exception CheckValueFacets(object value, XmlSchemaDatatype datatype) { }

	internal override Exception CheckValueFacets(XmlQualifiedName value, XmlSchemaDatatype datatype) { }

	internal override bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype) { }

	private bool MatchEnumeration(XmlQualifiedName value, ArrayList enumeration) { }

}

