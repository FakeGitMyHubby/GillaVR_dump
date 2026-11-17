namespace System.Xml;

[DebuggerDisplay("{debuggerDisplayProxy}")]
[DebuggerDisplay("{debuggerDisplayProxy}")]
[DefaultMember("Item")]
public abstract class XmlReader : Action<CreateDraftItemResponse>
{
	private static uint IsTextualNodeBitmap; //Field offset: 0x0
	private static uint CanReadContentAsBitmap; //Field offset: 0x4
	private static uint HasValueBitmap; //Field offset: 0x8

	public abstract int AttributeCount
	{
		 get { } //Length: 0
	}

	public abstract string BaseURI
	{
		 get { } //Length: 0
	}

	public virtual bool CanReadBinaryContent
	{
		 get { } //Length: 8
	}

	public virtual bool CanReadValueChunk
	{
		 get { } //Length: 8
	}

	public virtual bool CanResolveEntity
	{
		 get { } //Length: 8
	}

	public abstract int Depth
	{
		 get { } //Length: 0
	}

	internal virtual IDtdInfo DtdInfo
	{
		 get { } //Length: 8
	}

	public abstract bool EOF
	{
		 get { } //Length: 0
	}

	public virtual bool HasAttributes
	{
		 get { } //Length: 36
	}

	public virtual bool IsDefault
	{
		 get { } //Length: 8
	}

	internal bool IsDefaultInternal
	{
		 get { } //Length: 224
	}

	public abstract bool IsEmptyElement
	{
		 get { } //Length: 0
	}

	public abstract string LocalName
	{
		 get { } //Length: 0
	}

	public virtual string Name
	{
		 get { } //Length: 228
	}

	internal virtual XmlNamespaceManager NamespaceManager
	{
		 get { } //Length: 8
	}

	public abstract string NamespaceURI
	{
		 get { } //Length: 0
	}

	public abstract XmlNameTable NameTable
	{
		 get { } //Length: 0
	}

	public abstract XmlNodeType NodeType
	{
		 get { } //Length: 0
	}

	public abstract string Prefix
	{
		 get { } //Length: 0
	}

	public virtual char QuoteChar
	{
		 get { } //Length: 8
	}

	public abstract ReadState ReadState
	{
		 get { } //Length: 0
	}

	public virtual IXmlSchemaInfo SchemaInfo
	{
		 get { } //Length: 72
	}

	public virtual XmlReaderSettings Settings
	{
		 get { } //Length: 8
	}

	public abstract string Value
	{
		 get { } //Length: 0
	}

	public virtual Type ValueType
	{
		 get { } //Length: 48
	}

	public virtual string XmlLang
	{
		 get { } //Length: 24
	}

	public virtual XmlSpace XmlSpace
	{
		 get { } //Length: 8
	}

	private static XmlReader() { }

	protected XmlReader() { }

	private static string AddLineInfo(string message, IXmlLineInfo lineInfo) { }

	internal static int CalcBufferSize(Stream input) { }

	internal bool CanReadContentAs() { }

	internal static bool CanReadContentAs(XmlNodeType nodeType) { }

	public virtual void Close() { }

	public static XmlReader Create(TextReader input, XmlReaderSettings settings, string baseUri) { }

	public static XmlReader Create(Stream input, XmlReaderSettings settings, string baseUri) { }

	internal static Exception CreateReadContentAsException(string methodName, XmlNodeType nodeType, IXmlLineInfo lineInfo) { }

	internal Exception CreateReadContentAsException(string methodName) { }

	internal static Exception CreateReadElementContentAsException(string methodName, XmlNodeType nodeType, IXmlLineInfo lineInfo) { }

	internal Exception CreateReadElementContentAsException(string methodName) { }

	internal static XmlReader CreateSqlReader(Stream input, XmlReaderSettings settings, XmlParserContext inputContext) { }

	private XmlWriter CreateWriterForInnerOuterXml(StringWriter sw) { }

	public void Dispose() { }

	protected virtual void Dispose(bool disposing) { }

	private void FinishReadElementContentAsXxx() { }

	public abstract int get_AttributeCount() { }

	public abstract string get_BaseURI() { }

	public virtual bool get_CanReadBinaryContent() { }

	public virtual bool get_CanReadValueChunk() { }

	public virtual bool get_CanResolveEntity() { }

	public abstract int get_Depth() { }

	internal virtual IDtdInfo get_DtdInfo() { }

	public abstract bool get_EOF() { }

	public virtual bool get_HasAttributes() { }

	public virtual bool get_IsDefault() { }

	internal bool get_IsDefaultInternal() { }

	public abstract bool get_IsEmptyElement() { }

	public abstract string get_LocalName() { }

	public virtual string get_Name() { }

	internal virtual XmlNamespaceManager get_NamespaceManager() { }

	public abstract string get_NamespaceURI() { }

	public abstract XmlNameTable get_NameTable() { }

	public abstract XmlNodeType get_NodeType() { }

	public abstract string get_Prefix() { }

	public virtual char get_QuoteChar() { }

	public abstract ReadState get_ReadState() { }

	public virtual IXmlSchemaInfo get_SchemaInfo() { }

	public virtual XmlReaderSettings get_Settings() { }

	public abstract string get_Value() { }

	public virtual Type get_ValueType() { }

	public virtual string get_XmlLang() { }

	public virtual XmlSpace get_XmlSpace() { }

	public abstract string GetAttribute(int i) { }

	public abstract string GetAttribute(string name, string namespaceURI) { }

	public abstract string GetAttribute(string name) { }

	internal static bool HasValueInternal(XmlNodeType nodeType) { }

	internal string InternalReadContentAsString() { }

	public virtual bool IsStartElement(string localname, string ns) { }

	public virtual bool IsStartElement() { }

	internal static bool IsTextualNode(XmlNodeType nodeType) { }

	public abstract string LookupNamespace(string prefix) { }

	public abstract bool MoveToAttribute(string name, string ns) { }

	public virtual void MoveToAttribute(int i) { }

	public abstract bool MoveToAttribute(string name) { }

	public virtual XmlNodeType MoveToContent() { }

	public abstract bool MoveToElement() { }

	public abstract bool MoveToFirstAttribute() { }

	public abstract bool MoveToNextAttribute() { }

	public abstract bool Read() { }

	public abstract bool ReadAttributeValue() { }

	public virtual object ReadContentAs(Type returnType, IXmlNamespaceResolver namespaceResolver) { }

	public virtual int ReadContentAsBase64(byte[] buffer, int index, int count) { }

	public virtual int ReadContentAsBinHex(byte[] buffer, int index, int count) { }

	public virtual bool ReadContentAsBoolean() { }

	public virtual DateTime ReadContentAsDateTime() { }

	public virtual decimal ReadContentAsDecimal() { }

	public virtual double ReadContentAsDouble() { }

	public virtual float ReadContentAsFloat() { }

	public virtual int ReadContentAsInt() { }

	public virtual long ReadContentAsLong() { }

	public virtual object ReadContentAsObject() { }

	public virtual string ReadContentAsString() { }

	public virtual bool ReadElementContentAsBoolean() { }

	public virtual DateTime ReadElementContentAsDateTime() { }

	public virtual decimal ReadElementContentAsDecimal() { }

	public virtual double ReadElementContentAsDouble() { }

	public virtual float ReadElementContentAsFloat() { }

	public virtual int ReadElementContentAsInt() { }

	public virtual long ReadElementContentAsLong() { }

	public virtual string ReadElementContentAsString() { }

	[EditorBrowsable(1)]
	public virtual string ReadElementString() { }

	public virtual void ReadEndElement() { }

	public virtual string ReadInnerXml() { }

	public virtual void ReadStartElement() { }

	[EditorBrowsable(1)]
	public virtual string ReadString() { }

	public virtual int ReadValueChunk(char[] buffer, int index, int count) { }

	public abstract void ResolveEntity() { }

	private void SetNamespacesFlag(XmlTextWriter xtw) { }

	private bool SetupReadElementContentAsXxx(string methodName) { }

	public virtual void Skip() { }

	private bool SkipSubtree() { }

	private void WriteAttributeValue(XmlWriter xtw) { }

	private void WriteNode(XmlWriter xtw, bool defattr) { }

}

