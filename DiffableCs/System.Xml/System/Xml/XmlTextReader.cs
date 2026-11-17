namespace System.Xml;

[EditorBrowsable(1)]
public class XmlTextReader : XmlReader, T, Action<CreateExclusionGroupResult>
{
	private XmlTextReaderImpl impl; //Field offset: 0x10

	public override int AttributeCount
	{
		 get { } //Length: 32
	}

	public override string BaseURI
	{
		 get { } //Length: 32
	}

	public override bool CanReadBinaryContent
	{
		 get { } //Length: 8
	}

	public override bool CanReadValueChunk
	{
		 get { } //Length: 8
	}

	public override bool CanResolveEntity
	{
		 get { } //Length: 8
	}

	public override int Depth
	{
		 get { } //Length: 28
	}

	internal override IDtdInfo DtdInfo
	{
		 get { } //Length: 32
	}

	public EntityHandling EntityHandling
	{
		 set { } //Length: 24
	}

	public override bool EOF
	{
		 get { } //Length: 32
	}

	internal XmlTextReaderImpl Impl
	{
		 get { } //Length: 8
	}

	public override bool IsDefault
	{
		 get { } //Length: 32
	}

	public override bool IsEmptyElement
	{
		 get { } //Length: 32
	}

	public int LineNumber
	{
		 get { } //Length: 24
	}

	public int LinePosition
	{
		 get { } //Length: 24
	}

	public override string LocalName
	{
		 get { } //Length: 28
	}

	public override string Name
	{
		 get { } //Length: 28
	}

	internal override XmlNamespaceManager NamespaceManager
	{
		 get { } //Length: 32
	}

	public bool Namespaces
	{
		 get { } //Length: 24
	}

	public override string NamespaceURI
	{
		 get { } //Length: 28
	}

	public override XmlNameTable NameTable
	{
		 get { } //Length: 32
	}

	public override XmlNodeType NodeType
	{
		 get { } //Length: 28
	}

	public bool Normalization
	{
		 get { } //Length: 24
		 set { } //Length: 28
	}

	public override string Prefix
	{
		 get { } //Length: 28
	}

	public override char QuoteChar
	{
		 get { } //Length: 32
	}

	public override ReadState ReadState
	{
		 get { } //Length: 32
	}

	public override string Value
	{
		 get { } //Length: 28
	}

	public WhitespaceHandling WhitespaceHandling
	{
		 get { } //Length: 24
		 set { } //Length: 24
	}

	public override string XmlLang
	{
		 get { } //Length: 32
	}

	public XmlResolver XmlResolver
	{
		 set { } //Length: 24
	}

	public override XmlSpace XmlSpace
	{
		 get { } //Length: 32
	}

	internal bool XmlValidatingReaderCompatibilityMode
	{
		 set { } //Length: 28
	}

	public XmlTextReader(Stream input) { }

	public XmlTextReader(string url, Stream input, XmlNameTable nt) { }

	public XmlTextReader(TextReader input) { }

	public XmlTextReader(TextReader input, XmlNameTable nt) { }

	public override void Close() { }

	public override int get_AttributeCount() { }

	public override string get_BaseURI() { }

	public override bool get_CanReadBinaryContent() { }

	public override bool get_CanReadValueChunk() { }

	public override bool get_CanResolveEntity() { }

	public override int get_Depth() { }

	internal override IDtdInfo get_DtdInfo() { }

	public override bool get_EOF() { }

	internal XmlTextReaderImpl get_Impl() { }

	public override bool get_IsDefault() { }

	public override bool get_IsEmptyElement() { }

	public int get_LineNumber() { }

	public int get_LinePosition() { }

	public override string get_LocalName() { }

	public override string get_Name() { }

	internal override XmlNamespaceManager get_NamespaceManager() { }

	public bool get_Namespaces() { }

	public override string get_NamespaceURI() { }

	public override XmlNameTable get_NameTable() { }

	public override XmlNodeType get_NodeType() { }

	public bool get_Normalization() { }

	public override string get_Prefix() { }

	public override char get_QuoteChar() { }

	public override ReadState get_ReadState() { }

	public override string get_Value() { }

	public WhitespaceHandling get_WhitespaceHandling() { }

	public override string get_XmlLang() { }

	public override XmlSpace get_XmlSpace() { }

	public override string GetAttribute(string name) { }

	public override string GetAttribute(string localName, string namespaceURI) { }

	public override string GetAttribute(int i) { }

	public bool HasLineInfo() { }

	public override string LookupNamespace(string prefix) { }

	public override bool MoveToAttribute(string name) { }

	public override bool MoveToAttribute(string localName, string namespaceURI) { }

	public override void MoveToAttribute(int i) { }

	public override bool MoveToElement() { }

	public override bool MoveToFirstAttribute() { }

	public override bool MoveToNextAttribute() { }

	public override bool Read() { }

	public override bool ReadAttributeValue() { }

	public override int ReadContentAsBase64(byte[] buffer, int index, int count) { }

	public override int ReadContentAsBinHex(byte[] buffer, int index, int count) { }

	public override string ReadString() { }

	public override void ResolveEntity() { }

	public void set_EntityHandling(EntityHandling value) { }

	public void set_Normalization(bool value) { }

	public void set_WhitespaceHandling(WhitespaceHandling value) { }

	public void set_XmlResolver(XmlResolver value) { }

	internal void set_XmlValidatingReaderCompatibilityMode(bool value) { }

	public override void Skip() { }

	private IDictionary<string, string> System.Xml.IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope) { }

	private string System.Xml.IXmlNamespaceResolver.LookupNamespace(string prefix) { }

	private string System.Xml.IXmlNamespaceResolver.LookupPrefix(string namespaceName) { }

}

