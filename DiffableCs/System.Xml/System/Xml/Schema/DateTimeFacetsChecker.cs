namespace System.Xml.Schema;

internal class DateTimeFacetsChecker : FacetsChecker
{

	public DateTimeFacetsChecker() { }

	internal override Exception CheckValueFacets(object value, XmlSchemaDatatype datatype) { }

	internal override Exception CheckValueFacets(DateTime value, XmlSchemaDatatype datatype) { }

	internal override bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype) { }

	private bool MatchEnumeration(DateTime value, ArrayList enumeration, XmlSchemaDatatype datatype) { }

}

