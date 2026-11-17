namespace System.Xml.Schema;

internal abstract class FacetsChecker
{
	private struct Map
	{
		internal char match; //Field offset: 0x0
		internal string replacement; //Field offset: 0x8

		internal Map(char m, string r) { }

	}


	protected FacetsChecker() { }

	internal virtual Exception CheckLexicalFacets(ref string parseString, XmlSchemaDatatype datatype) { }

	internal Exception CheckPatternFacets(RestrictionFacets restriction, string value) { }

	internal virtual Exception CheckValueFacets(decimal value, XmlSchemaDatatype datatype) { }

	internal virtual Exception CheckValueFacets(XmlQualifiedName value, XmlSchemaDatatype datatype) { }

	internal virtual Exception CheckValueFacets(TimeSpan value, XmlSchemaDatatype datatype) { }

	internal virtual Exception CheckValueFacets(object value, XmlSchemaDatatype datatype) { }

	internal virtual Exception CheckValueFacets(float value, XmlSchemaDatatype datatype) { }

	internal virtual Exception CheckValueFacets(byte[] value, XmlSchemaDatatype datatype) { }

	internal virtual Exception CheckValueFacets(DateTime value, XmlSchemaDatatype datatype) { }

	internal virtual Exception CheckValueFacets(short value, XmlSchemaDatatype datatype) { }

	internal virtual Exception CheckValueFacets(int value, XmlSchemaDatatype datatype) { }

	internal virtual Exception CheckValueFacets(long value, XmlSchemaDatatype datatype) { }

	internal virtual Exception CheckValueFacets(double value, XmlSchemaDatatype datatype) { }

	internal virtual Exception CheckValueFacets(string value, XmlSchemaDatatype datatype) { }

	internal void CheckWhitespaceFacets(ref string s, XmlSchemaDatatype datatype) { }

	internal virtual RestrictionFacets ConstructRestriction(DatatypeImplementation datatype, XmlSchemaObjectCollection facets, XmlNameTable nameTable) { }

	internal virtual bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype) { }

	internal static decimal Power(int x, int y) { }

}

