namespace System.Xml;

internal class XsdValidatingReader : XmlReader, Action<DeleteAppleResponse>, T, Action<DeleteDataConnectionResponse>
{
	private enum CachingReaderState : int
	{
		None = null,
		Init = null,
		Record = null,
		Replay = null,
		ReaderClosed = null,
		Error = null,
	}

	private static Type TypeOfString; //Field offset: 0x0
	private XmlReader coreReader; //Field offset: 0x10
	private IXmlNamespaceResolver coreReaderNSResolver; //Field offset: 0x18
	private IXmlNamespaceResolver thisNSResolver; //Field offset: 0x20
	private XmlSchemaValidator validator; //Field offset: 0x28
	private XmlResolver xmlResolver; //Field offset: 0x30
	private ValidationEventHandler validationEvent; //Field offset: 0x38
	private ValidatingReaderState validationState; //Field offset: 0x40
	private XmlValueGetter valueGetter; //Field offset: 0x48
	private XmlNamespaceManager nsManager; //Field offset: 0x50
	private bool manageNamespaces; //Field offset: 0x58
	private bool processInlineSchema; //Field offset: 0x59
	private bool replayCache; //Field offset: 0x5A
	private ValidatingReaderNodeData cachedNode; //Field offset: 0x60
	private AttributePSVIInfo attributePSVI; //Field offset: 0x68
	private int attributeCount; //Field offset: 0x70
	private int coreReaderAttributeCount; //Field offset: 0x74
	private int currentAttrIndex; //Field offset: 0x78
	private AttributePSVIInfo[] attributePSVINodes; //Field offset: 0x80
	private ArrayList defaultAttributes; //Field offset: 0x88
	private Parser inlineSchemaParser; //Field offset: 0x90
	private object atomicValue; //Field offset: 0x98
	private XmlSchemaInfo xmlSchemaInfo; //Field offset: 0xA0
	private string originalAtomicValueString; //Field offset: 0xA8
	private XmlNameTable coreReaderNameTable; //Field offset: 0xB0
	private XsdCachingReader cachingReader; //Field offset: 0xB8
	private ValidatingReaderNodeData textNode; //Field offset: 0xC0
	private string NsXmlNs; //Field offset: 0xC8
	private string NsXs; //Field offset: 0xD0
	private string NsXsi; //Field offset: 0xD8
	private string XsiType; //Field offset: 0xE0
	private string XsiNil; //Field offset: 0xE8
	private string XsdSchema; //Field offset: 0xF0
	private string XsiSchemaLocation; //Field offset: 0xF8
	private string XsiNoNamespaceSchemaLocation; //Field offset: 0x100
	private XmlCharType xmlCharType; //Field offset: 0x108
	private IXmlLineInfo lineInfo; //Field offset: 0x110
	private ReadContentAsBinaryHelper readBinaryHelper; //Field offset: 0x118
	private ValidatingReaderState savedState; //Field offset: 0x120

	public override int AttributeCount
	{
		 get { } //Length: 8
	}

	private XmlSchemaInfo AttributeSchemaInfo
	{
		 get { } //Length: 24
	}

	private XmlSchemaType AttributeXmlType
	{
		 get { } //Length: 40
	}

	public override string BaseURI
	{
		 get { } //Length: 32
	}

	public override bool CanReadBinaryContent
	{
		 get { } //Length: 8
	}

	public override int Depth
	{
		 get { } //Length: 60
	}

	private XmlSchemaType ElementXmlType
	{
		 get { } //Length: 24
	}

	public override bool EOF
	{
		 get { } //Length: 32
	}

	public override bool IsDefault
	{
		 get { } //Length: 52
	}

	public override bool IsEmptyElement
	{
		 get { } //Length: 32
	}

	public int LineNumber
	{
		 get { } //Length: 176
	}

	public int LinePosition
	{
		 get { } //Length: 176
	}

	public override string LocalName
	{
		 get { } //Length: 60
	}

	public override string Name
	{
		 get { } //Length: 280
	}

	public override string NamespaceURI
	{
		 get { } //Length: 60
	}

	public override XmlNameTable NameTable
	{
		 get { } //Length: 8
	}

	public override XmlNodeType NodeType
	{
		 get { } //Length: 136
	}

	public override string Prefix
	{
		 get { } //Length: 60
	}

	public override char QuoteChar
	{
		 get { } //Length: 32
	}

	public override ReadState ReadState
	{
		 get { } //Length: 52
	}

	public override IXmlSchemaInfo SchemaInfo
	{
		 get { } //Length: 4
	}

	public override XmlReaderSettings Settings
	{
		 get { } //Length: 208
	}

	private bool System.Xml.Schema.IXmlSchemaInfo.IsDefault
	{
		 get { } //Length: 136
	}

	private bool System.Xml.Schema.IXmlSchemaInfo.IsNil
	{
		 get { } //Length: 72
	}

	private XmlSchemaSimpleType System.Xml.Schema.IXmlSchemaInfo.MemberType
	{
		 get { } //Length: 128
	}

	private XmlSchemaAttribute System.Xml.Schema.IXmlSchemaInfo.SchemaAttribute
	{
		 get { } //Length: 68
	}

	private XmlSchemaElement System.Xml.Schema.IXmlSchemaInfo.SchemaElement
	{
		 get { } //Length: 84
	}

	private XmlSchemaType System.Xml.Schema.IXmlSchemaInfo.SchemaType
	{
		 get { } //Length: 92
	}

	private XmlSchemaValidity System.Xml.Schema.IXmlSchemaInfo.Validity
	{
		 get { } //Length: 144
	}

	public override string Value
	{
		 get { } //Length: 60
	}

	public override Type ValueType
	{
		 get { } //Length: 200
	}

	public override string XmlLang
	{
		 get { } //Length: 32
	}

	public override XmlSpace XmlSpace
	{
		 get { } //Length: 32
	}

	internal XsdValidatingReader(XmlReader reader, XmlResolver xmlResolver, XmlReaderSettings readerSettings, XmlSchemaObject partialValidationType) { }

	internal XsdValidatingReader(XmlReader reader, XmlResolver xmlResolver, XmlReaderSettings readerSettings) { }

	private AttributePSVIInfo AddAttributePSVI(int attIndex) { }

	internal void CachingCallBack(XsdCachingReader cachingReader) { }

	private void ClearAttributesInfo() { }

	public override void Close() { }

	internal ValidatingReaderNodeData CreateDummyTextNode(string attributeValue, int depth) { }

	public override int get_AttributeCount() { }

	private XmlSchemaInfo get_AttributeSchemaInfo() { }

	private XmlSchemaType get_AttributeXmlType() { }

	public override string get_BaseURI() { }

	public override bool get_CanReadBinaryContent() { }

	public override int get_Depth() { }

	private XmlSchemaType get_ElementXmlType() { }

	public override bool get_EOF() { }

	public override bool get_IsDefault() { }

	public override bool get_IsEmptyElement() { }

	public int get_LineNumber() { }

	public int get_LinePosition() { }

	public override string get_LocalName() { }

	public override string get_Name() { }

	public override string get_NamespaceURI() { }

	public override XmlNameTable get_NameTable() { }

	public override XmlNodeType get_NodeType() { }

	public override string get_Prefix() { }

	public override char get_QuoteChar() { }

	public override ReadState get_ReadState() { }

	public override IXmlSchemaInfo get_SchemaInfo() { }

	public override XmlReaderSettings get_Settings() { }

	public override string get_Value() { }

	public override Type get_ValueType() { }

	public override string get_XmlLang() { }

	public override XmlSpace get_XmlSpace() { }

	public override string GetAttribute(string name, string namespaceURI) { }

	public override string GetAttribute(string name) { }

	public override string GetAttribute(int i) { }

	private AttributePSVIInfo GetAttributePSVI(string name) { }

	private AttributePSVIInfo GetAttributePSVI(string localName, string ns) { }

	private XsdCachingReader GetCachingReader() { }

	private ValidatingReaderNodeData GetDefaultAttribute(string attrLocalName, string ns, bool updatePosition) { }

	private ValidatingReaderNodeData GetDefaultAttribute(string name, bool updatePosition) { }

	private void GetIsDefault() { }

	private void GetMemberType() { }

	private string GetOriginalAtomicValueStringOfElement() { }

	private object GetStringValue() { }

	public bool HasLineInfo() { }

	private void Init() { }

	private object InternalReadContentAsObject(bool unwrapTypedValue, out string originalStringValue) { }

	private object InternalReadContentAsObject() { }

	private object InternalReadContentAsObject(bool unwrapTypedValue) { }

	private object InternalReadElementContentAsObject(out XmlSchemaType xmlType) { }

	private object InternalReadElementContentAsObject(out XmlSchemaType xmlType, bool unwrapTypedValue) { }

	private object InternalReadElementContentAsObject(out XmlSchemaType xmlType, bool unwrapTypedValue, out string originalString) { }

	private bool IsXSDRoot(string localName, string ns) { }

	public override string LookupNamespace(string prefix) { }

	public override bool MoveToAttribute(string name, string ns) { }

	public override void MoveToAttribute(int i) { }

	public override bool MoveToAttribute(string name) { }

	public override bool MoveToElement() { }

	public override bool MoveToFirstAttribute() { }

	public override bool MoveToNextAttribute() { }

	private void ProcessElementEvent() { }

	private void ProcessEndElementEvent() { }

	private void ProcessInlineSchema() { }

	private void ProcessReaderEvent() { }

	public override bool Read() { }

	private void ReadAheadForMemberType() { }

	public override bool ReadAttributeValue() { }

	public override object ReadContentAs(Type returnType, IXmlNamespaceResolver namespaceResolver) { }

	public override int ReadContentAsBase64(byte[] buffer, int index, int count) { }

	public override int ReadContentAsBinHex(byte[] buffer, int index, int count) { }

	public override bool ReadContentAsBoolean() { }

	public override DateTime ReadContentAsDateTime() { }

	public override decimal ReadContentAsDecimal() { }

	public override double ReadContentAsDouble() { }

	public override float ReadContentAsFloat() { }

	public override int ReadContentAsInt() { }

	public override long ReadContentAsLong() { }

	public override object ReadContentAsObject() { }

	public override string ReadContentAsString() { }

	public override bool ReadElementContentAsBoolean() { }

	public override DateTime ReadElementContentAsDateTime() { }

	public override decimal ReadElementContentAsDecimal() { }

	public override double ReadElementContentAsDouble() { }

	public override float ReadElementContentAsFloat() { }

	public override int ReadElementContentAsInt() { }

	public override long ReadElementContentAsLong() { }

	public override string ReadElementContentAsString() { }

	private object ReadTillEndElement() { }

	public override void ResolveEntity() { }

	private object ReturnBoxedValue(object typedValue, XmlSchemaType xmlType, bool unWrap) { }

	private void SetupValidator(XmlReaderSettings readerSettings, XmlReader reader, XmlSchemaObject partialValidationType) { }

	public override void Skip() { }

	private void SwitchReader() { }

	private IDictionary<string, string> System.Xml.IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope) { }

	private string System.Xml.IXmlNamespaceResolver.LookupNamespace(string prefix) { }

	private string System.Xml.IXmlNamespaceResolver.LookupPrefix(string namespaceName) { }

	private bool System.Xml.Schema.IXmlSchemaInfo.get_IsDefault() { }

	private bool System.Xml.Schema.IXmlSchemaInfo.get_IsNil() { }

	private XmlSchemaSimpleType System.Xml.Schema.IXmlSchemaInfo.get_MemberType() { }

	private XmlSchemaAttribute System.Xml.Schema.IXmlSchemaInfo.get_SchemaAttribute() { }

	private XmlSchemaElement System.Xml.Schema.IXmlSchemaInfo.get_SchemaElement() { }

	private XmlSchemaType System.Xml.Schema.IXmlSchemaInfo.get_SchemaType() { }

	private XmlSchemaValidity System.Xml.Schema.IXmlSchemaInfo.get_Validity() { }

	private void ValidateAttributes() { }

}

