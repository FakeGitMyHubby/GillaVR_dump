namespace System.Xml.Schema;

internal class StringFacetsChecker : FacetsChecker
{
	private static Regex languagePattern; //Field offset: 0x0

	private static Regex LanguagePattern
	{
		 get { } //Length: 176
	}

	public StringFacetsChecker() { }

	private Exception CheckBuiltInFacets(string s, XmlTypeCode typeCode, bool verifyUri) { }

	internal override Exception CheckValueFacets(object value, XmlSchemaDatatype datatype) { }

	internal override Exception CheckValueFacets(string value, XmlSchemaDatatype datatype) { }

	internal Exception CheckValueFacets(string value, XmlSchemaDatatype datatype, bool verifyUri) { }

	private static Regex get_LanguagePattern() { }

	internal override bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype) { }

	private bool MatchEnumeration(string value, ArrayList enumeration, XmlSchemaDatatype datatype) { }

}

