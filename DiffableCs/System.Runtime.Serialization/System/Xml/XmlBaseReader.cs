namespace System.Xml;

[DefaultMember("Item")]
internal abstract class XmlBaseReader : XmlDictionaryReader
{
	private class AttributeSorter : T
	{
		private object[] indeces; //Field offset: 0x10
		private XmlAttributeNode[] attributeNodes; //Field offset: 0x18
		private int attributeCount; //Field offset: 0x20
		private int attributeIndex1; //Field offset: 0x24
		private int attributeIndex2; //Field offset: 0x28

		public AttributeSorter() { }

		public void Close() { }

		public int Compare(object obj1, object obj2) { }

		public int CompareQNameType(QNameType type1, QNameType type2) { }

		public void GetIndeces(out int attributeIndex1, out int attributeIndex2) { }

		private bool IsSorted() { }

		public bool Sort(XmlAttributeNode[] attributeNodes, int attributeCount) { }

		private bool Sort() { }

	}

	protected class Namespace
	{
		private PrefixHandle prefix; //Field offset: 0x10
		private StringHandle uri; //Field offset: 0x18
		private int depth; //Field offset: 0x20
		private Namespace outerUri; //Field offset: 0x28
		private string uriString; //Field offset: 0x30

		public int Depth
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public Namespace OuterUri
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public PrefixHandle Prefix
		{
			 get { } //Length: 8
		}

		public StringHandle Uri
		{
			 get { } //Length: 8
		}

		public Namespace(XmlBufferReader bufferReader) { }

		public void Clear() { }

		public int get_Depth() { }

		public Namespace get_OuterUri() { }

		public PrefixHandle get_Prefix() { }

		public StringHandle get_Uri() { }

		public bool IsUri(string s) { }

		public bool IsUri(XmlDictionaryString s) { }

		public void set_Depth(int value) { }

		public void set_OuterUri(Namespace value) { }

	}

	private class NamespaceManager
	{
		protected enum XmlNodeFlags : int
		{
			None = null,
			CanGetAttribute = null,
			CanMoveToElement = null,
			HasValue = null,
			AtomicValue = null,
			SkipValue = null,
			HasContent = null,
		}

		private static Namespace emptyNamespace; //Field offset: 0x0
		private static Namespace xmlNamespace; //Field offset: 0x8
		private XmlBufferReader bufferReader; //Field offset: 0x10
		private Namespace[] namespaces; //Field offset: 0x18
		private int nsCount; //Field offset: 0x20
		private int depth; //Field offset: 0x24
		private Namespace[] shortPrefixUri; //Field offset: 0x28
		private XmlAttribute[] attributes; //Field offset: 0x30
		private int attributeCount; //Field offset: 0x38
		private XmlSpace space; //Field offset: 0x3C
		private string lang; //Field offset: 0x40

		public static Namespace EmptyNamespace
		{
			 get { } //Length: 88
		}

		public string XmlLang
		{
			 get { } //Length: 8
		}

		public static Namespace XmlNamespace
		{
			 get { } //Length: 420
		}

		public XmlSpace XmlSpace
		{
			 get { } //Length: 8
		}

		private static NamespaceManager() { }

		public NamespaceManager(XmlBufferReader bufferReader) { }

		private void AddAttribute() { }

		public void AddLangAttribute(string lang) { }

		public Namespace AddNamespace() { }

		public void AddSpaceAttribute(XmlSpace space) { }

		public void Clear() { }

		public void Close() { }

		public void EnterScope() { }

		public void ExitScope() { }

		public static Namespace get_EmptyNamespace() { }

		public string get_XmlLang() { }

		public static Namespace get_XmlNamespace() { }

		public XmlSpace get_XmlSpace() { }

		public Namespace LookupNamespace(PrefixHandleType prefix) { }

		public Namespace LookupNamespace(PrefixHandle prefix) { }

		public Namespace LookupNamespace(string prefix) { }

		public void Register(Namespace nameSpace) { }

		private bool TryGetShortPrefix(string s, out PrefixHandleType shortPrefix) { }

	}

	protected enum QNameType : int
	{
		Normal = null,
		Xmlns = null,
	}

	protected class XmlAtomicTextNode : XmlTextNode
	{

		public XmlAtomicTextNode(XmlBufferReader bufferReader) { }

	}

	private class XmlAttribute
	{
		private XmlSpace space; //Field offset: 0x10
		private string lang; //Field offset: 0x18
		private int depth; //Field offset: 0x20

		public int Depth
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public string XmlLang
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public XmlSpace XmlSpace
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public XmlAttribute() { }

		public int get_Depth() { }

		public string get_XmlLang() { }

		public XmlSpace get_XmlSpace() { }

		public void set_Depth(int value) { }

		public void set_XmlLang(string value) { }

		public void set_XmlSpace(XmlSpace value) { }

	}

	protected class XmlAttributeNode : XmlNode
	{

		public XmlAttributeNode(XmlBufferReader bufferReader) { }

		private XmlAttributeNode(PrefixHandle prefix, StringHandle localName, ValueHandle value) { }

	}

	protected class XmlAttributeTextNode : XmlTextNode
	{

		public XmlAttributeTextNode(PrefixHandle prefix, StringHandle localName, ValueHandle value) { }

	}

	protected class XmlClosedNode : XmlNode
	{

		public XmlClosedNode(XmlBufferReader bufferReader) { }

	}

	protected class XmlCommentNode : XmlNode
	{

		public XmlCommentNode(XmlBufferReader bufferReader) { }

	}

	protected class XmlComplexTextNode : XmlTextNode
	{

		public XmlComplexTextNode(XmlBufferReader bufferReader) { }

	}

	protected class XmlDeclarationNode : XmlNode
	{

		public XmlDeclarationNode(XmlBufferReader bufferReader) { }

	}

	protected class XmlElementNode : XmlNode
	{
		private XmlEndElementNode endElementNode; //Field offset: 0x60
		private int bufferOffset; //Field offset: 0x68

		public int BufferOffset
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public XmlEndElementNode EndElement
		{
			 get { } //Length: 8
		}

		public XmlElementNode(XmlBufferReader bufferReader) { }

		private XmlElementNode(PrefixHandle prefix, StringHandle localName, ValueHandle value) { }

		public int get_BufferOffset() { }

		public XmlEndElementNode get_EndElement() { }

		public void set_BufferOffset(int value) { }

	}

	protected class XmlEndElementNode : XmlNode
	{

		public XmlEndElementNode(PrefixHandle prefix, StringHandle localName, ValueHandle value) { }

	}

	protected class XmlEndOfFileNode : XmlNode
	{

		public XmlEndOfFileNode(XmlBufferReader bufferReader) { }

	}

	protected class XmlInitialNode : XmlNode
	{

		public XmlInitialNode(XmlBufferReader bufferReader) { }

	}

	protected class XmlNode
	{
		private enum StringHandleType : int
		{
			Dictionary = null,
			UTF8 = null,
			EscapedUTF8 = null,
			ConstString = null,
		}

		private XmlNodeType nodeType; //Field offset: 0x10
		private PrefixHandle prefix; //Field offset: 0x18
		private StringHandle localName; //Field offset: 0x20
		private ValueHandle value; //Field offset: 0x28
		private Namespace ns; //Field offset: 0x30
		private bool hasValue; //Field offset: 0x38
		private bool canGetAttribute; //Field offset: 0x39
		private bool canMoveToElement; //Field offset: 0x3A
		private ReadState readState; //Field offset: 0x3C
		private XmlAttributeTextNode attributeTextNode; //Field offset: 0x40
		private bool exitScope; //Field offset: 0x48
		private int depthDelta; //Field offset: 0x4C
		private bool isAtomicValue; //Field offset: 0x50
		private bool skipValue; //Field offset: 0x51
		private QNameType qnameType; //Field offset: 0x54
		private bool hasContent; //Field offset: 0x58
		private bool isEmptyElement; //Field offset: 0x59
		private char quoteChar; //Field offset: 0x5A

		public XmlAttributeTextNode AttributeText
		{
			 get { } //Length: 8
		}

		public bool CanGetAttribute
		{
			 get { } //Length: 8
		}

		public bool CanMoveToElement
		{
			 get { } //Length: 8
		}

		public int DepthDelta
		{
			 get { } //Length: 8
		}

		public bool ExitScope
		{
			 get { } //Length: 8
		}

		public bool HasContent
		{
			 get { } //Length: 8
		}

		public bool IsAtomicValue
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public bool IsEmptyElement
		{
			 get { } //Length: 8
		}

		public StringHandle LocalName
		{
			 get { } //Length: 8
		}

		public Namespace Namespace
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public XmlNodeType NodeType
		{
			 get { } //Length: 8
		}

		public PrefixHandle Prefix
		{
			 get { } //Length: 8
		}

		public QNameType QNameType
		{
			 get { } //Length: 8
			 set { } //Length: 8
		}

		public char QuoteChar
		{
			 get { } //Length: 8
		}

		public ReadState ReadState
		{
			 get { } //Length: 8
		}

		public bool SkipValue
		{
			 get { } //Length: 8
		}

		public ValueHandle Value
		{
			 get { } //Length: 8
		}

		public string ValueAsString
		{
			 get { } //Length: 56
		}

		protected XmlNode(XmlNodeType nodeType, PrefixHandle prefix, StringHandle localName, ValueHandle value, XmlNodeFlags nodeFlags, ReadState readState, XmlAttributeTextNode attributeTextNode, int depthDelta) { }

		public XmlAttributeTextNode get_AttributeText() { }

		public bool get_CanGetAttribute() { }

		public bool get_CanMoveToElement() { }

		public int get_DepthDelta() { }

		public bool get_ExitScope() { }

		public bool get_HasContent() { }

		public bool get_IsAtomicValue() { }

		public bool get_IsEmptyElement() { }

		public StringHandle get_LocalName() { }

		public Namespace get_Namespace() { }

		public XmlNodeType get_NodeType() { }

		public PrefixHandle get_Prefix() { }

		public QNameType get_QNameType() { }

		public char get_QuoteChar() { }

		public ReadState get_ReadState() { }

		public bool get_SkipValue() { }

		public ValueHandle get_Value() { }

		public string get_ValueAsString() { }

		public bool IsLocalName(string localName) { }

		public bool IsLocalName(XmlDictionaryString localName) { }

		public bool IsLocalNameAndNamespaceUri(string localName, string ns) { }

		public bool IsNamespaceUri(string ns) { }

		public bool IsNamespaceUri(XmlDictionaryString ns) { }

		public bool IsPrefixAndLocalName(string prefix, string localName) { }

		public void set_IsAtomicValue(bool value) { }

		public void set_Namespace(Namespace value) { }

		public void set_QNameType(QNameType value) { }

		public bool TryGetLocalNameAsDictionaryString(out XmlDictionaryString localName) { }

		public bool TryGetNamespaceUriAsDictionaryString(out XmlDictionaryString ns) { }

		public bool TryGetValueAsDictionaryString(out XmlDictionaryString value) { }

	}

	protected class XmlTextNode : XmlNode
	{

		protected XmlTextNode(XmlNodeType nodeType, PrefixHandle prefix, StringHandle localName, ValueHandle value, XmlNodeFlags nodeFlags, ReadState readState, XmlAttributeTextNode attributeTextNode, int depthDelta) { }

	}

	private static XmlInitialNode initialNode; //Field offset: 0x0
	private static XmlEndOfFileNode endOfFileNode; //Field offset: 0x8
	private static XmlClosedNode closedNode; //Field offset: 0x10
	private static BinHexEncoding binhexEncoding; //Field offset: 0x18
	private static Base64Encoding base64Encoding; //Field offset: 0x20
	private XmlBufferReader bufferReader; //Field offset: 0x10
	private XmlNode node; //Field offset: 0x18
	private NamespaceManager nsMgr; //Field offset: 0x20
	private XmlElementNode[] elementNodes; //Field offset: 0x28
	private XmlAttributeNode[] attributeNodes; //Field offset: 0x30
	private XmlAtomicTextNode atomicTextNode; //Field offset: 0x38
	private int depth; //Field offset: 0x40
	private int attributeCount; //Field offset: 0x44
	private int attributeStart; //Field offset: 0x48
	private XmlDictionaryReaderQuotas quotas; //Field offset: 0x50
	private XmlNameTable nameTable; //Field offset: 0x58
	private XmlDeclarationNode declarationNode; //Field offset: 0x60
	private XmlComplexTextNode complexTextNode; //Field offset: 0x68
	private XmlCommentNode commentNode; //Field offset: 0x70
	private XmlElementNode rootElementNode; //Field offset: 0x78
	private int attributeIndex; //Field offset: 0x80
	private char[] chars; //Field offset: 0x88
	private string prefix; //Field offset: 0x90
	private string localName; //Field offset: 0x98
	private string ns; //Field offset: 0xA0
	private string value; //Field offset: 0xA8
	private int trailCharCount; //Field offset: 0xB0
	private int trailByteCount; //Field offset: 0xB4
	private char[] trailChars; //Field offset: 0xB8
	private byte[] trailBytes; //Field offset: 0xC0
	private bool rootElement; //Field offset: 0xC8
	private bool readingElement; //Field offset: 0xC9
	private XmlSigningNodeWriter signingWriter; //Field offset: 0xD0
	private bool signing; //Field offset: 0xD8
	private AttributeSorter attributeSorter; //Field offset: 0xE0

	public override int AttributeCount
	{
		 get { } //Length: 40
	}

	private static Base64Encoding Base64Encoding
	{
		 get { } //Length: 196
	}

	public override string BaseURI
	{
		 get { } //Length: 24
	}

	private static BinHexEncoding BinHexEncoding
	{
		 get { } //Length: 196
	}

	protected XmlBufferReader BufferReader
	{
		 get { } //Length: 8
	}

	public override bool CanReadBinaryContent
	{
		 get { } //Length: 8
	}

	public override bool CanReadValueChunk
	{
		 get { } //Length: 8
	}

	public sealed override int Depth
	{
		 get { } //Length: 32
	}

	protected XmlElementNode ElementNode
	{
		 get { } //Length: 68
	}

	public override bool EOF
	{
		 get { } //Length: 32
	}

	public override bool IsDefault
	{
		 get { } //Length: 8
	}

	public sealed override bool IsEmptyElement
	{
		 get { } //Length: 24
	}

	public override string LocalName
	{
		 get { } //Length: 68
	}

	public override string NamespaceURI
	{
		 get { } //Length: 68
	}

	public override XmlNameTable NameTable
	{
		 get { } //Length: 408
	}

	protected XmlNode Node
	{
		 get { } //Length: 8
	}

	public sealed override XmlNodeType NodeType
	{
		 get { } //Length: 24
	}

	protected bool OutsideRootElement
	{
		 get { } //Length: 16
	}

	public override string Prefix
	{
		 get { } //Length: 240
	}

	public override XmlDictionaryReaderQuotas Quotas
	{
		 get { } //Length: 8
	}

	public override char QuoteChar
	{
		 get { } //Length: 24
	}

	public override ReadState ReadState
	{
		 get { } //Length: 24
	}

	protected bool Signing
	{
		 get { } //Length: 8
	}

	public override string Value
	{
		 get { } //Length: 64
	}

	public override Type ValueType
	{
		 get { } //Length: 236
	}

	public override string XmlLang
	{
		 get { } //Length: 24
	}

	public override XmlSpace XmlSpace
	{
		 get { } //Length: 24
	}

	private static XmlBaseReader() { }

	protected XmlBaseReader() { }

	private XmlAttributeNode AddAttribute(QNameType qnameType, bool isAtomicValue) { }

	protected XmlAttributeNode AddAttribute() { }

	protected Namespace AddNamespace() { }

	protected XmlAttributeNode AddXmlnsAttribute(Namespace ns) { }

	private void CheckAttributes(XmlAttributeNode[] attributeNodes, int attributeCount) { }

	private bool CheckDeclAttribute(int index, string localName, string value, bool checkLower, string valueSR) { }

	private bool CheckStandalone(int attr) { }

	public override void Close() { }

	protected XmlElementNode EnterScope() { }

	protected void ExitScope() { }

	protected void FixXmlAttribute(XmlAttributeNode attributeNode) { }

	public override int get_AttributeCount() { }

	private static Base64Encoding get_Base64Encoding() { }

	public override string get_BaseURI() { }

	private static BinHexEncoding get_BinHexEncoding() { }

	protected XmlBufferReader get_BufferReader() { }

	public override bool get_CanReadBinaryContent() { }

	public override bool get_CanReadValueChunk() { }

	public sealed override int get_Depth() { }

	protected XmlElementNode get_ElementNode() { }

	public override bool get_EOF() { }

	public override bool get_IsDefault() { }

	public sealed override bool get_IsEmptyElement() { }

	public override string get_LocalName() { }

	public override string get_NamespaceURI() { }

	public override XmlNameTable get_NameTable() { }

	protected XmlNode get_Node() { }

	public sealed override XmlNodeType get_NodeType() { }

	protected bool get_OutsideRootElement() { }

	public override string get_Prefix() { }

	public override XmlDictionaryReaderQuotas get_Quotas() { }

	public override char get_QuoteChar() { }

	public override ReadState get_ReadState() { }

	protected bool get_Signing() { }

	public override string get_Value() { }

	public override Type get_ValueType() { }

	public override string get_XmlLang() { }

	public override XmlSpace get_XmlSpace() { }

	public override string GetAttribute(int index) { }

	public override string GetAttribute(string name) { }

	public override string GetAttribute(string localName, string namespaceUri) { }

	private XmlAttributeNode GetAttributeNode(string localName, string namespaceUri) { }

	private XmlAttributeNode GetAttributeNode(int index) { }

	private XmlAttributeNode GetAttributeNode(string name) { }

	private char[] GetCharBuffer(int count) { }

	private string GetLocalName(bool enforceAtomization) { }

	private string GetNamespaceUri(bool enforceAtomization) { }

	public string GetOpenElements() { }

	public override int IndexOfLocalName(XmlDictionaryString[] localNames, XmlDictionaryString namespaceUri) { }

	public override bool IsLocalName(string localName) { }

	public override bool IsLocalName(XmlDictionaryString localName) { }

	public override bool IsNamespaceUri(string namespaceUri) { }

	public override bool IsNamespaceUri(XmlDictionaryString namespaceUri) { }

	public sealed override bool IsStartElement() { }

	public override bool IsStartElement(XmlDictionaryString localName, XmlDictionaryString namespaceUri) { }

	public override bool IsStartElement(string localName, string namespaceUri) { }

	protected Namespace LookupNamespace(PrefixHandle prefix) { }

	protected Namespace LookupNamespace(PrefixHandleType prefix) { }

	public override string LookupNamespace(string prefix) { }

	protected XmlAtomicTextNode MoveToAtomicText() { }

	public override bool MoveToAttribute(string localName, string namespaceUri) { }

	public override void MoveToAttribute(int index) { }

	public override bool MoveToAttribute(string name) { }

	protected XmlCommentNode MoveToComment() { }

	protected XmlComplexTextNode MoveToComplexText() { }

	public override XmlNodeType MoveToContent() { }

	protected XmlDeclarationNode MoveToDeclaration() { }

	public override bool MoveToElement() { }

	protected void MoveToEndElement() { }

	protected void MoveToEndOfFile() { }

	public override bool MoveToFirstAttribute() { }

	protected void MoveToInitial(XmlDictionaryReaderQuotas quotas) { }

	public override bool MoveToNextAttribute() { }

	protected void MoveToNode(XmlNode node) { }

	protected void ProcessAttributes() { }

	private void ProcessAttributes(XmlAttributeNode[] attributeNodes, int attributeCount) { }

	public override bool ReadAttributeValue() { }

	private int ReadBytes(Encoding encoding, int byteBlock, int charBlock, byte[] buffer, int offset, int byteCount, bool readContent) { }

	public override object ReadContentAs(Type type, IXmlNamespaceResolver namespaceResolver) { }

	public override int ReadContentAsBase64(byte[] buffer, int offset, int count) { }

	public override byte[] ReadContentAsBase64() { }

	public override int ReadContentAsBinHex(byte[] buffer, int offset, int count) { }

	public override bool ReadContentAsBoolean() { }

	public override DateTime ReadContentAsDateTime() { }

	public override decimal ReadContentAsDecimal() { }

	public override double ReadContentAsDouble() { }

	public override float ReadContentAsFloat() { }

	public override Guid ReadContentAsGuid() { }

	public override int ReadContentAsInt() { }

	public override long ReadContentAsLong() { }

	public override object ReadContentAsObject() { }

	public override string ReadContentAsString() { }

	public override TimeSpan ReadContentAsTimeSpan() { }

	public override UniqueId ReadContentAsUniqueId() { }

	public override string ReadElementContentAsString() { }

	public override string ReadElementString() { }

	public override void ReadEndElement() { }

	public override void ReadStartElement() { }

	public override int ReadValueAsBase64(byte[] buffer, int offset, int count) { }

	public override int ReadValueChunk(char[] chars, int offset, int count) { }

	public override void ResolveEntity() { }

	private void SignAttribute(XmlSigningNodeWriter writer, XmlAttributeNode attributeNode) { }

	private void SignEndElement(XmlSigningNodeWriter writer) { }

	private void SignNode(XmlSigningNodeWriter writer) { }

	protected void SignNode() { }

	private void SignStartElement(XmlSigningNodeWriter writer) { }

	public override void Skip() { }

	private void SkipValue(XmlNode node) { }

	public override bool TryGetBase64ContentLength(out int length) { }

	public override bool TryGetLocalNameAsDictionaryString(out XmlDictionaryString localName) { }

	public override bool TryGetNamespaceUriAsDictionaryString(out XmlDictionaryString localName) { }

	public override bool TryGetValueAsDictionaryString(out XmlDictionaryString value) { }

}

