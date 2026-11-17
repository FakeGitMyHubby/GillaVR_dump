namespace System.Runtime.Serialization;

[DefaultMember("Item")]
internal class XmlSerializableReader : XmlReader, Func<Vector3, ValueTuple<PointerEvent, int, float>, EventBase>, T
{
	private XmlReaderDelegator xmlReader; //Field offset: 0x10
	private int startDepth; //Field offset: 0x18
	private bool isRootEmptyElement; //Field offset: 0x1C
	private XmlReader innerReader; //Field offset: 0x20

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
		 get { } //Length: 32
	}

	public override bool CanReadValueChunk
	{
		 get { } //Length: 32
	}

	public override bool CanResolveEntity
	{
		 get { } //Length: 32
	}

	public override int Depth
	{
		 get { } //Length: 28
	}

	public override bool EOF
	{
		 get { } //Length: 32
	}

	public override bool HasAttributes
	{
		 get { } //Length: 32
	}

	private XmlReader InnerReader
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

	public override string LocalName
	{
		 get { } //Length: 28
	}

	public override string Name
	{
		 get { } //Length: 28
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

	public override IXmlSchemaInfo SchemaInfo
	{
		 get { } //Length: 32
	}

	public override XmlReaderSettings Settings
	{
		 get { } //Length: 28
	}

	private int System.Xml.IXmlLineInfo.LineNumber
	{
		 get { } //Length: 196
	}

	private int System.Xml.IXmlLineInfo.LinePosition
	{
		 get { } //Length: 196
	}

	private bool System.Xml.Serialization.IXmlTextParser.Normalized
	{
		 get { } //Length: 192
		 set { } //Length: 220
	}

	private WhitespaceHandling System.Xml.Serialization.IXmlTextParser.WhitespaceHandling
	{
		 get { } //Length: 196
		 set { } //Length: 220
	}

	public override string Value
	{
		 get { } //Length: 28
	}

	public override Type ValueType
	{
		 get { } //Length: 32
	}

	public override string XmlLang
	{
		 get { } //Length: 32
	}

	public override XmlSpace XmlSpace
	{
		 get { } //Length: 32
	}

	public XmlSerializableReader() { }

	internal void BeginRead(XmlReaderDelegator xmlReader) { }

	public override void Close() { }

	internal void EndRead() { }

	public override int get_AttributeCount() { }

	public override string get_BaseURI() { }

	public override bool get_CanReadBinaryContent() { }

	public override bool get_CanReadValueChunk() { }

	public override bool get_CanResolveEntity() { }

	public override int get_Depth() { }

	public override bool get_EOF() { }

	public override bool get_HasAttributes() { }

	private XmlReader get_InnerReader() { }

	public override bool get_IsDefault() { }

	public override bool get_IsEmptyElement() { }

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

	public override string GetAttribute(int i) { }

	public override string GetAttribute(string name) { }

	public override bool IsStartElement() { }

	public override bool IsStartElement(string localname, string ns) { }

	public override string LookupNamespace(string prefix) { }

	public override bool MoveToAttribute(string name) { }

	public override bool MoveToAttribute(string name, string ns) { }

	public override void MoveToAttribute(int i) { }

	public override XmlNodeType MoveToContent() { }

	public override bool MoveToElement() { }

	public override bool MoveToFirstAttribute() { }

	public override bool MoveToNextAttribute() { }

	public override bool Read() { }

	public override bool ReadAttributeValue() { }

	public override object ReadContentAs(Type returnType, IXmlNamespaceResolver namespaceResolver) { }

	public override int ReadContentAsBase64(byte[] buffer, int index, int count) { }

	public override int ReadContentAsBinHex(byte[] buffer, int index, int count) { }

	public override bool ReadContentAsBoolean() { }

	public override DateTime ReadContentAsDateTime() { }

	public override double ReadContentAsDouble() { }

	public override int ReadContentAsInt() { }

	public override long ReadContentAsLong() { }

	public override object ReadContentAsObject() { }

	public override string ReadContentAsString() { }

	public override string ReadString() { }

	public override int ReadValueChunk(char[] buffer, int index, int count) { }

	public override void ResolveEntity() { }

	private int System.Xml.IXmlLineInfo.get_LineNumber() { }

	private int System.Xml.IXmlLineInfo.get_LinePosition() { }

	private bool System.Xml.IXmlLineInfo.HasLineInfo() { }

	private bool System.Xml.Serialization.IXmlTextParser.get_Normalized() { }

	private WhitespaceHandling System.Xml.Serialization.IXmlTextParser.get_WhitespaceHandling() { }

	private void System.Xml.Serialization.IXmlTextParser.set_Normalized(bool value) { }

	private void System.Xml.Serialization.IXmlTextParser.set_WhitespaceHandling(WhitespaceHandling value) { }

}

