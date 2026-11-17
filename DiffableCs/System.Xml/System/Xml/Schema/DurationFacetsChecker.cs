namespace System.Xml.Schema;

internal class DurationFacetsChecker : FacetsChecker
{

	public DurationFacetsChecker() { }

	internal override Exception CheckValueFacets(object value, XmlSchemaDatatype datatype) { }

	internal override Exception CheckValueFacets(TimeSpan value, XmlSchemaDatatype datatype) { }

	internal override bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype) { }

	private bool MatchEnumeration(TimeSpan value, ArrayList enumeration) { }

}

