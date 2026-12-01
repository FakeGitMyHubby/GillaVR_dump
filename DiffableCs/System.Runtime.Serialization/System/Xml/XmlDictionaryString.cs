namespace System.Xml;

public class XmlDictionaryString
{
	private class XmlWrappedReader : XmlDictionaryReader, List<LigatureSubstitutionRecord>
	{
		private XmlReader reader; //Field offset: 0x10
		private XmlNamespaceManager nsMgr; //Field offset: 0x18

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

		public int LineNumber
		{
			 get { } //Length: 188
		}

		public int LinePosition
		{
			 get { } //Length: 188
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

		public XmlWrappedReader(XmlReader reader, XmlNamespaceManager nsMgr) { }

		public override void Close() { }

		public override int get_AttributeCount() { }

		public override string get_BaseURI() { }

		public override bool get_CanReadBinaryContent() { }

		public override bool get_CanReadValueChunk() { }

		public override int get_Depth() { }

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

		public override string get_Value() { }

		public override Type get_ValueType() { }

		public override string get_XmlLang() { }

		public override XmlSpace get_XmlSpace() { }

		public override string GetAttribute(string name, string namespaceUri) { }

		public override string GetAttribute(int index) { }

		public override string GetAttribute(string name) { }

		public bool HasLineInfo() { }

		public override bool IsStartElement(string localName, string namespaceUri) { }

		public override string LookupNamespace(string namespaceUri) { }

		public override bool MoveToAttribute(string name, string namespaceUri) { }

		public override bool MoveToAttribute(string name) { }

		public override void MoveToAttribute(int index) { }

		public override bool MoveToElement() { }

		public override bool MoveToFirstAttribute() { }

		public override bool MoveToNextAttribute() { }

		public override bool Read() { }

		public override bool ReadAttributeValue() { }

		public override object ReadContentAs(Type type, IXmlNamespaceResolver namespaceResolver) { }

		public override int ReadContentAsBase64(byte[] buffer, int offset, int count) { }

		public override int ReadContentAsBinHex(byte[] buffer, int offset, int count) { }

		public override bool ReadContentAsBoolean() { }

		public override DateTime ReadContentAsDateTime() { }

		public override decimal ReadContentAsDecimal() { }

		public override double ReadContentAsDouble() { }

		public override float ReadContentAsFloat() { }

		public override int ReadContentAsInt() { }

		public override long ReadContentAsLong() { }

		public override string ReadContentAsString() { }

		public override void ReadEndElement() { }

		public override string ReadInnerXml() { }

		public override string ReadString() { }

		public override int ReadValueChunk(char[] chars, int offset, int count) { }

		public override void ResolveEntity() { }

	}

	private static EmptyStringDictionary emptyStringDictionary; //Field offset: 0x0
	private IXmlDictionary dictionary; //Field offset: 0x10
	private string value; //Field offset: 0x18
	private int key; //Field offset: 0x20
	private byte[] buffer; //Field offset: 0x28

	public IXmlDictionary Dictionary
	{
		 get { } //Length: 8
	}

	public static XmlDictionaryString Empty
	{
		 get { } //Length: 100
	}

	public int Key
	{
		 get { } //Length: 8
	}

	public string Value
	{
		 get { } //Length: 8
	}

	private static XmlDictionaryString() { }

	public XmlDictionaryString(IXmlDictionary dictionary, string value, int key) { }

	public IXmlDictionary get_Dictionary() { }

	public static XmlDictionaryString get_Empty() { }

	public int get_Key() { }

	public string get_Value() { }

	internal static string GetString(XmlDictionaryString s) { }

	public override string ToString() { }

	internal byte[] ToUTF8() { }

}

