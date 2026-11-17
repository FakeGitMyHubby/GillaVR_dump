namespace System.Xml.Schema;

internal class Numeric2FacetsChecker : FacetsChecker
{

	public Numeric2FacetsChecker() { }

	internal override Exception CheckValueFacets(object value, XmlSchemaDatatype datatype) { }

	internal override Exception CheckValueFacets(double value, XmlSchemaDatatype datatype) { }

	internal override Exception CheckValueFacets(float value, XmlSchemaDatatype datatype) { }

	internal override bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype) { }

	private bool MatchEnumeration(double value, ArrayList enumeration, XmlValueConverter valueConverter) { }

}

