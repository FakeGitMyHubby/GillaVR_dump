namespace System.Xml;

internal class DtdParser : INamedProperties<BoundsInt>
{
	private class Entry
	{
		internal string str; //Field offset: 0x10
		internal int hashCode; //Field offset: 0x18
		internal Entry next; //Field offset: 0x20

		internal Entry(string str, int hashCode, Entry next) { }

	}

	private enum LiteralType : int
	{
		AttributeValue = null,
		EntityReplText = null,
		SystemOrPublicID = null,
	}

	private enum ScanningFunction : int
	{
		SubsetContent = null,
		Name = null,
		QName = null,
		Nmtoken = null,
		Doctype1 = null,
		Doctype2 = null,
		Element1 = null,
		Element2 = null,
		Element3 = null,
		Element4 = null,
		Element5 = null,
		Element6 = null,
		Element7 = null,
		Attlist1 = null,
		Attlist2 = null,
		Attlist3 = null,
		Attlist4 = null,
		Attlist5 = null,
		Attlist6 = null,
		Attlist7 = null,
		Entity1 = null,
		Entity2 = null,
		Entity3 = null,
		Notation1 = null,
		CondSection1 = null,
		CondSection2 = null,
		CondSection3 = null,
		Literal = null,
		SystemId = null,
		PublicId1 = null,
		PublicId2 = null,
		ClosingTag = null,
		ParamEntitySpace = null,
		None = null,
	}

	private enum Token : int
	{
		CDATA = null,
		ID = null,
		IDREF = null,
		IDREFS = null,
		ENTITY = null,
		ENTITIES = null,
		NMTOKEN = null,
		NMTOKENS = null,
		NOTATION = null,
		None = null,
		PERef = null,
		AttlistDecl = null,
		ElementDecl = null,
		EntityDecl = null,
		NotationDecl = null,
		Comment = null,
		PI = null,
		CondSectionStart = null,
		CondSectionEnd = null,
		Eof = null,
		REQUIRED = null,
		IMPLIED = null,
		FIXED = null,
		QName = null,
		Name = null,
		Nmtoken = null,
		Quote = null,
		LeftParen = null,
		RightParen = null,
		GreaterThan = null,
		Or = null,
		LeftBracket = null,
		RightBracket = null,
		PUBLIC = null,
		SYSTEM = null,
		Literal = null,
		DOCTYPE = null,
		NData = null,
		Percent = null,
		Star = null,
		QMark = null,
		Plus = null,
		PCDATA = null,
		Comma = null,
		ANY = null,
		EMPTY = null,
		IGNORE = null,
		INCLUDE = null,
	}

	private class UndeclaredNotation
	{
		internal string name; //Field offset: 0x10
		internal int lineNo; //Field offset: 0x18
		internal int linePos; //Field offset: 0x1C
		internal UndeclaredNotation next; //Field offset: 0x20

		internal UndeclaredNotation(string name, int lineNo, int linePos) { }

	}

	private IDtdParserAdapter readerAdapter; //Field offset: 0x10
	private IDtdParserAdapterWithValidation readerAdapterWithValidation; //Field offset: 0x18
	private XmlNameTable nameTable; //Field offset: 0x20
	private SchemaInfo schemaInfo; //Field offset: 0x28
	private XmlCharType xmlCharType; //Field offset: 0x30
	private string systemId; //Field offset: 0x38
	private string publicId; //Field offset: 0x40
	private bool normalize; //Field offset: 0x48
	private bool validate; //Field offset: 0x49
	private bool supportNamespaces; //Field offset: 0x4A
	private bool v1Compat; //Field offset: 0x4B
	private char[] chars; //Field offset: 0x50
	private int charsUsed; //Field offset: 0x58
	private int curPos; //Field offset: 0x5C
	private ScanningFunction scanningFunction; //Field offset: 0x60
	private ScanningFunction nextScaningFunction; //Field offset: 0x64
	private ScanningFunction savedScanningFunction; //Field offset: 0x68
	private bool whitespaceSeen; //Field offset: 0x6C
	private int tokenStartPos; //Field offset: 0x70
	private int colonPos; //Field offset: 0x74
	private StringBuilder internalSubsetValueSb; //Field offset: 0x78
	private int externalEntitiesDepth; //Field offset: 0x80
	private int currentEntityId; //Field offset: 0x84
	private bool freeFloatingDtd; //Field offset: 0x88
	private bool hasFreeFloatingInternalSubset; //Field offset: 0x89
	private StringBuilder stringBuilder; //Field offset: 0x90
	private int condSectionDepth; //Field offset: 0x98
	private LineInfo literalLineInfo; //Field offset: 0x9C
	private char literalQuoteChar; //Field offset: 0xA4
	private string documentBaseUri; //Field offset: 0xA8
	private string externalDtdBaseUri; //Field offset: 0xB0
	private Dictionary<string, UndeclaredNotation> undeclaredNotations; //Field offset: 0xB8
	private int[] condSectionEntityIds; //Field offset: 0xC0

	private string BaseUriStr
	{
		 get { } //Length: 280
	}

	private bool IgnoreEntityReferences
	{
		 get { } //Length: 16
	}

	private int LineNo
	{
		 get { } //Length: 164
	}

	private int LinePos
	{
		 get { } //Length: 176
	}

	private bool Normalize
	{
		 get { } //Length: 8
	}

	private bool ParsingInternalSubset
	{
		 get { } //Length: 16
	}

	private bool ParsingTopLevelMarkup
	{
		 get { } //Length: 48
	}

	private bool SaveInternalSubsetValue
	{
		 get { } //Length: 192
	}

	private bool SupportNamespaces
	{
		 get { } //Length: 8
	}

	private DtdParser() { }

	private void AddUndeclaredNotation(string notationName) { }

	internal static IDtdParser Create() { }

	private bool EatPublicKeyword() { }

	private bool EatSystemKeyword() { }

	private string get_BaseUriStr() { }

	private bool get_IgnoreEntityReferences() { }

	private int get_LineNo() { }

	private int get_LinePos() { }

	private bool get_Normalize() { }

	private bool get_ParsingInternalSubset() { }

	private bool get_ParsingTopLevelMarkup() { }

	private bool get_SaveInternalSubsetValue() { }

	private bool get_SupportNamespaces() { }

	private XmlQualifiedName GetNameQualified(bool canHavePrefix) { }

	private string GetNameString() { }

	private string GetNmtokenString() { }

	private Token GetToken(bool needWhiteSpace) { }

	private string GetValue() { }

	private string GetValueWithStrippedSpaces() { }

	private bool HandleEntityEnd(bool inLiteral) { }

	private bool HandleEntityReference(bool paramEntity, bool inLiteral, bool inAttribute) { }

	private bool HandleEntityReference(XmlQualifiedName entityName, bool paramEntity, bool inLiteral, bool inAttribute) { }

	private void Initialize(IDtdParserAdapter readerAdapter) { }

	private void InitializeFreeFloatingDtd(string baseUri, string docTypeName, string publicId, string systemId, string internalSubset, IDtdParserAdapter adapter) { }

	private bool IsAttributeValueType(Token token) { }

	private void LoadParsingBuffer() { }

	private void OnUnexpectedError() { }

	private void Parse(bool saveInternalSubset) { }

	private void ParseAttlistDecl() { }

	private void ParseAttlistDefault(SchemaAttDef attrDef, bool ignoreErrors) { }

	private void ParseAttlistType(SchemaAttDef attrDef, SchemaElementDecl elementDecl, bool ignoreErrors) { }

	private void ParseComment() { }

	private void ParseCondSection() { }

	private void ParseElementDecl() { }

	private void ParseElementMixedContent(ParticleContentValidator pcv, int startParenEntityId) { }

	private void ParseElementOnlyContent(ParticleContentValidator pcv, int startParenEntityId) { }

	private void ParseEntityDecl() { }

	private void ParseExternalId(Token idTokenType, Token declType, out string publicId, out string systemId) { }

	private void ParseExternalSubset() { }

	private void ParseFreeFloatingDtd() { }

	private void ParseHowMany(ParticleContentValidator pcv) { }

	private void ParseInDocumentDtd(bool saveInternalSubset) { }

	private void ParseInternalSubset() { }

	private void ParseNotationDecl() { }

	private void ParsePI() { }

	private void ParseSubset() { }

	private string ParseUnexpectedToken(int startPos) { }

	private int ReadData() { }

	private bool ReadDataInName() { }

	private void SaveParsingBuffer() { }

	private void SaveParsingBuffer(int internalSubsetValueEndPos) { }

	private Token ScanAttlist1() { }

	private Token ScanAttlist2() { }

	private Token ScanAttlist3() { }

	private Token ScanAttlist4() { }

	private Token ScanAttlist5() { }

	private Token ScanAttlist6() { }

	private Token ScanAttlist7() { }

	private Token ScanClosingTag() { }

	private Token ScanCondSection1() { }

	private Token ScanCondSection2() { }

	private Token ScanCondSection3() { }

	private Token ScanDoctype1() { }

	private Token ScanDoctype2() { }

	private Token ScanElement1() { }

	private Token ScanElement2() { }

	private Token ScanElement3() { }

	private Token ScanElement4() { }

	private Token ScanElement5() { }

	private Token ScanElement6() { }

	private Token ScanElement7() { }

	private Token ScanEntity1() { }

	private Token ScanEntity2() { }

	private Token ScanEntity3() { }

	private XmlQualifiedName ScanEntityName() { }

	private Token ScanLiteral(LiteralType literalType) { }

	private void ScanName() { }

	private Token ScanNameExpected() { }

	private void ScanNmtoken() { }

	private Token ScanNmtokenExpected() { }

	private Token ScanNotation1() { }

	private Token ScanPublicId1() { }

	private Token ScanPublicId2() { }

	private void ScanQName(bool isQName) { }

	private void ScanQName() { }

	private Token ScanQNameExpected() { }

	private Token ScanSubsetContent() { }

	private Token ScanSystemId() { }

	private void SendValidationEvent(XmlSeverityType severity, string code, string arg) { }

	private void SendValidationEvent(int pos, XmlSeverityType severity, string code, string arg) { }

	private void SendValidationEvent(XmlSeverityType severity, XmlSchemaException e) { }

	internal static string StripSpaces(string value) { }

	private IDtdInfo System.Xml.IDtdParser.ParseFreeFloatingDtd(string baseUri, string docTypeName, string publicId, string systemId, string internalSubset, IDtdParserAdapter adapter) { }

	private IDtdInfo System.Xml.IDtdParser.ParseInternalDtd(IDtdParserAdapter adapter, bool saveInternalSubset) { }

	private void Throw(int curPos, string res) { }

	private void Throw(int curPos, string res, string arg) { }

	private void Throw(int curPos, string res, string[] args) { }

	private void Throw(string res, string arg, int lineNo, int linePos) { }

	private void ThrowInvalidChar(int pos, string data, int invCharPos) { }

	private void ThrowInvalidChar(char[] data, int length, int invCharPos) { }

	private void ThrowUnexpectedToken(int pos, string expectedToken) { }

	private void ThrowUnexpectedToken(int pos, string expectedToken1, string expectedToken2) { }

	private SchemaEntity VerifyEntityReference(XmlQualifiedName entityName, bool paramEntity, bool mustBeDeclared, bool inAttribute) { }

}

