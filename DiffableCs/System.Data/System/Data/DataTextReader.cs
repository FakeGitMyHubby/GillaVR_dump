namespace System.Data;

internal sealed class DataTextReader : XmlReader
{
	private XmlReader _xmlreader; //Field offset: 0x10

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

	public override XmlReaderSettings Settings
	{
		 get { } //Length: 28
	}

	public override string Value
	{
		 get { } //Length: 28
	}

	public override string XmlLang
	{
		 get { } //Length: 32
	}

	public override XmlSpace XmlSpace
	{
		 get { } //Length: 32
	}

	private DataTextReader(XmlReader input) { }

	public override void Close() { }

	internal static XmlReader CreateReader(XmlReader xr) { }

	public override int get_AttributeCount() { }

	public override string get_BaseURI() { }

	public override bool get_CanReadBinaryContent() { }

	public override bool get_CanReadValueChunk() { }

	public override bool get_CanResolveEntity() { }

	public override int get_Depth() { }

	public override bool get_EOF() { }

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

	public override XmlReaderSettings get_Settings() { }

	public override string get_Value() { }

	public override string get_XmlLang() { }

	public override XmlSpace get_XmlSpace() { }

	public override string GetAttribute(int i) { }

	public override string GetAttribute(string name) { }

	public override string GetAttribute(string localName, string namespaceURI) { }

	public override string LookupNamespace(string prefix) { }

	public override bool MoveToAttribute(string name) { }

	public override void MoveToAttribute(int i) { }

	public override bool MoveToAttribute(string localName, string namespaceURI) { }

	public override bool MoveToElement() { }

	public override bool MoveToFirstAttribute() { }

	public override bool MoveToNextAttribute() { }

	public override bool Read() { }

	public override bool ReadAttributeValue() { }

	public override int ReadContentAsBase64(byte[] buffer, int index, int count) { }

	public override int ReadContentAsBinHex(byte[] buffer, int index, int count) { }

	public override string ReadString() { }

	public override void ResolveEntity() { }

	public override void Skip() { }

}

