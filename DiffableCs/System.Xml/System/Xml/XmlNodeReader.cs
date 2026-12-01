namespace System.Xml;

public class XmlNodeReader : XmlReader, INamedProperties<Angle>
{
	private XmlNodeReaderNavigator readerNav; //Field offset: 0x10
	private XmlNodeType nodeType; //Field offset: 0x18
	private int curDepth; //Field offset: 0x1C
	private ReadState readState; //Field offset: 0x20
	private bool fEOF; //Field offset: 0x24
	private bool bResolveEntity; //Field offset: 0x25
	private bool bStartFromDocument; //Field offset: 0x26
	private bool bInReadBinary; //Field offset: 0x27
	private ReadContentAsBinaryHelper readBinaryHelper; //Field offset: 0x28

	public override int AttributeCount
	{
		 get { } //Length: 56
	}

	public override string BaseURI
	{
		 get { } //Length: 24
	}

	public override bool CanReadBinaryContent
	{
		 get { } //Length: 8
	}

	public override bool CanResolveEntity
	{
		 get { } //Length: 8
	}

	public override int Depth
	{
		 get { } //Length: 8
	}

	internal override IDtdInfo DtdInfo
	{
		 get { } //Length: 36
	}

	public override bool EOF
	{
		 get { } //Length: 36
	}

	public override bool HasAttributes
	{
		 get { } //Length: 36
	}

	public override bool IsDefault
	{
		 get { } //Length: 44
	}

	public override bool IsEmptyElement
	{
		 get { } //Length: 44
	}

	public override string LocalName
	{
		 get { } //Length: 60
	}

	public override string Name
	{
		 get { } //Length: 60
	}

	public override string NamespaceURI
	{
		 get { } //Length: 60
	}

	public override XmlNameTable NameTable
	{
		 get { } //Length: 24
	}

	public override XmlNodeType NodeType
	{
		 get { } //Length: 28
	}

	public override string Prefix
	{
		 get { } //Length: 60
	}

	public override ReadState ReadState
	{
		 get { } //Length: 8
	}

	public override IXmlSchemaInfo SchemaInfo
	{
		 get { } //Length: 44
	}

	public override string Value
	{
		 get { } //Length: 60
	}

	public override string XmlLang
	{
		 get { } //Length: 60
	}

	public override XmlSpace XmlSpace
	{
		 get { } //Length: 44
	}

	public XmlNodeReader(XmlNode node) { }

	public override void Close() { }

	private void FinishReadBinary() { }

	public override int get_AttributeCount() { }

	public override string get_BaseURI() { }

	public override bool get_CanReadBinaryContent() { }

	public override bool get_CanResolveEntity() { }

	public override int get_Depth() { }

	internal override IDtdInfo get_DtdInfo() { }

	public override bool get_EOF() { }

	public override bool get_HasAttributes() { }

	public override bool get_IsDefault() { }

	public override bool get_IsEmptyElement() { }

	public override string get_LocalName() { }

	public override string get_Name() { }

	public override string get_NamespaceURI() { }

	public override XmlNameTable get_NameTable() { }

	public override XmlNodeType get_NodeType() { }

	public override string get_Prefix() { }

	public override ReadState get_ReadState() { }

	public override IXmlSchemaInfo get_SchemaInfo() { }

	public override string get_Value() { }

	public override string get_XmlLang() { }

	public override XmlSpace get_XmlSpace() { }

	public override string GetAttribute(int attributeIndex) { }

	public override string GetAttribute(string name) { }

	public override string GetAttribute(string name, string namespaceURI) { }

	internal bool IsInReadingStates() { }

	public override string LookupNamespace(string prefix) { }

	public override bool MoveToAttribute(string name, string namespaceURI) { }

	public override void MoveToAttribute(int attributeIndex) { }

	public override bool MoveToAttribute(string name) { }

	public override bool MoveToElement() { }

	public override bool MoveToFirstAttribute() { }

	public override bool MoveToNextAttribute() { }

	private bool Read(bool fSkipChildren) { }

	public override bool Read() { }

	public override bool ReadAttributeValue() { }

	private bool ReadAtZeroLevel(bool fSkipChildren) { }

	public override int ReadContentAsBase64(byte[] buffer, int index, int count) { }

	public override int ReadContentAsBinHex(byte[] buffer, int index, int count) { }

	private bool ReadForward(bool fSkipChildren) { }

	private bool ReadNextNode(bool fSkipChildren) { }

	public override string ReadString() { }

	private void ReSetReadingMarks() { }

	public override void ResolveEntity() { }

	private void SetEndOfFile() { }

	public override void Skip() { }

	private IDictionary<string, string> System.Xml.IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope) { }

	private string System.Xml.IXmlNamespaceResolver.LookupNamespace(string prefix) { }

	private string System.Xml.IXmlNamespaceResolver.LookupPrefix(string namespaceName) { }

}

