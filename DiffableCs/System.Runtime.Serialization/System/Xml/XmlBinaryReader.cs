namespace System.Xml;

internal class XmlBinaryReader : XmlBaseReader
{
	private class NamespaceManager
	{
		private class QuotaNameTable : XmlNameTable
		{
			private XmlDictionaryReader reader; //Field offset: 0x10
			private XmlNameTable nameTable; //Field offset: 0x18
			private int maxCharCount; //Field offset: 0x20
			private int charCount; //Field offset: 0x24

			public QuotaNameTable(XmlDictionaryReader reader, int maxCharCount) { }

			private void Add(int charCount) { }

			public override string Add(char[] chars, int offset, int count) { }

			public override string Add(string value) { }

			public override string Get(char[] chars, int offset, int count) { }

			public override string Get(string value) { }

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

			public void Clear() { }

			public int get_Depth() { }

			public string get_XmlLang() { }

			public XmlSpace get_XmlSpace() { }

			public void set_Depth(int value) { }

			public void set_XmlLang(string value) { }

			public void set_XmlSpace(XmlSpace value) { }

		}

		private Namespace[] namespaces; //Field offset: 0x10
		private Namespace lastNameSpace; //Field offset: 0x18
		private int nsCount; //Field offset: 0x20
		private int depth; //Field offset: 0x24
		private XmlAttribute[] attributes; //Field offset: 0x28
		private int attributeCount; //Field offset: 0x30
		private XmlSpace space; //Field offset: 0x34
		private string lang; //Field offset: 0x38
		private int namespaceBoundary; //Field offset: 0x40
		private int nsTop; //Field offset: 0x44
		private Namespace defaultNamespace; //Field offset: 0x48

		public string XmlLang
		{
			 get { } //Length: 8
		}

		public XmlSpace XmlSpace
		{
			 get { } //Length: 8
		}

		public NamespaceManager() { }

		private void AddAttribute() { }

		public void AddLangAttribute(string lang) { }

		public string AddNamespace(string uri, XmlDictionaryString uriDictionaryString) { }

		public void AddNamespace(string prefix, string uri, XmlDictionaryString uriDictionaryString) { }

		public void AddNamespaceIfNotDeclared(string prefix, string uri, XmlDictionaryString uriDictionaryString) { }

		public void AddSpaceAttribute(XmlSpace space) { }

		public void Clear() { }

		public void Close() { }

		public void DeclareNamespaces(XmlNodeWriter writer) { }

		public void EnterScope() { }

		public void ExitScope() { }

		public string get_XmlLang() { }

		public XmlSpace get_XmlSpace() { }

		public string LookupAttributePrefix(string ns) { }

		public string LookupNamespace(string prefix) { }

		public string LookupPrefix(string ns) { }

	}

	private bool isTextWithEndElement; //Field offset: 0xE8
	private bool buffered; //Field offset: 0xE9
	private ArrayState arrayState; //Field offset: 0xEC
	private int arrayCount; //Field offset: 0xF0
	private int maxBytesPerRead; //Field offset: 0xF4
	private XmlBinaryNodeType arrayNodeType; //Field offset: 0xF8
	private OnXmlDictionaryReaderClose onClose; //Field offset: 0x100

	public XmlBinaryReader() { }

	private bool CanOptimizeReadElementContent() { }

	private void CheckArray(Array array, int offset, int count) { }

	public override void Close() { }

	private XmlBinaryNodeType GetNodeType() { }

	private void InsertNode(XmlBinaryNodeType nodeType, int length) { }

	public override bool IsStartArray(out Type type) { }

	private bool IsStartArray(string localName, string namespaceUri, XmlBinaryNodeType nodeType) { }

	private bool IsStartArray(XmlDictionaryString localName, XmlDictionaryString namespaceUri, XmlBinaryNodeType nodeType) { }

	private bool IsValidArrayType(XmlBinaryNodeType nodeType) { }

	private void MoveToArrayElement() { }

	private XmlAtomicTextNode MoveToAtomicTextWithEndElement() { }

	private void MoveToInitial(XmlDictionaryReaderQuotas quotas, XmlBinaryReaderSession session, OnXmlDictionaryReaderClose onClose) { }

	public override bool Read() { }

	private int ReadArray(DateTime[] array, int offset, int count) { }

	public override int ReadArray(XmlDictionaryString localName, XmlDictionaryString namespaceUri, short[] array, int offset, int count) { }

	public override int ReadArray(string localName, string namespaceUri, short[] array, int offset, int count) { }

	private int ReadArray(short[] array, int offset, int count) { }

	public override int ReadArray(XmlDictionaryString localName, XmlDictionaryString namespaceUri, bool[] array, int offset, int count) { }

	private int ReadArray(Guid[] array, int offset, int count) { }

	public override int ReadArray(XmlDictionaryString localName, XmlDictionaryString namespaceUri, DateTime[] array, int offset, int count) { }

	private int ReadArray(bool[] array, int offset, int count) { }

	public override int ReadArray(string localName, string namespaceUri, Guid[] array, int offset, int count) { }

	public override int ReadArray(XmlDictionaryString localName, XmlDictionaryString namespaceUri, Guid[] array, int offset, int count) { }

	private int ReadArray(TimeSpan[] array, int offset, int count) { }

	public override int ReadArray(string localName, string namespaceUri, bool[] array, int offset, int count) { }

	private int ReadArray(int[] array, int offset, int count) { }

	public override int ReadArray(XmlDictionaryString localName, XmlDictionaryString namespaceUri, int[] array, int offset, int count) { }

	public override int ReadArray(string localName, string namespaceUri, DateTime[] array, int offset, int count) { }

	private int ReadArray(long[] array, int offset, int count) { }

	public override int ReadArray(string localName, string namespaceUri, long[] array, int offset, int count) { }

	public override int ReadArray(XmlDictionaryString localName, XmlDictionaryString namespaceUri, long[] array, int offset, int count) { }

	private int ReadArray(float[] array, int offset, int count) { }

	public override int ReadArray(XmlDictionaryString localName, XmlDictionaryString namespaceUri, float[] array, int offset, int count) { }

	private int ReadArray(double[] array, int offset, int count) { }

	public override int ReadArray(string localName, string namespaceUri, double[] array, int offset, int count) { }

	public override int ReadArray(XmlDictionaryString localName, XmlDictionaryString namespaceUri, double[] array, int offset, int count) { }

	private int ReadArray(decimal[] array, int offset, int count) { }

	public override int ReadArray(string localName, string namespaceUri, decimal[] array, int offset, int count) { }

	public override int ReadArray(XmlDictionaryString localName, XmlDictionaryString namespaceUri, decimal[] array, int offset, int count) { }

	public override int ReadArray(string localName, string namespaceUri, int[] array, int offset, int count) { }

	public override int ReadArray(string localName, string namespaceUri, float[] array, int offset, int count) { }

	public override int ReadArray(XmlDictionaryString localName, XmlDictionaryString namespaceUri, TimeSpan[] array, int offset, int count) { }

	public override int ReadArray(string localName, string namespaceUri, TimeSpan[] array, int offset, int count) { }

	private void ReadArray() { }

	private void ReadAttributes() { }

	private void ReadAttributes2() { }

	private void ReadAttributeText(XmlAttributeTextNode textNode) { }

	private void ReadBinaryText(XmlTextNode textNode, int length) { }

	private int ReadDictionaryKey() { }

	private void ReadDictionaryName(StringHandle s) { }

	public override bool ReadElementContentAsBoolean() { }

	public override DateTime ReadElementContentAsDateTime() { }

	public override decimal ReadElementContentAsDecimal() { }

	public override double ReadElementContentAsDouble() { }

	public override float ReadElementContentAsFloat() { }

	public override Guid ReadElementContentAsGuid() { }

	public override int ReadElementContentAsInt() { }

	public override string ReadElementContentAsString() { }

	public override TimeSpan ReadElementContentAsTimeSpan() { }

	private int ReadMultiByteUInt31() { }

	private void ReadName(ValueHandle value) { }

	private void ReadName(PrefixHandle prefix) { }

	private void ReadName(StringHandle handle) { }

	private bool ReadNode() { }

	private void ReadPartialBinaryText(bool withEndElement, int length) { }

	private void ReadPartialUnicodeText(bool withEndElement, int length) { }

	private void ReadPartialUTF8Text(bool withEndElement, int length) { }

	private void ReadText(XmlTextNode textNode, ValueHandleType type, int length) { }

	private void ReadTextWithEndElement() { }

	private int ReadUInt16() { }

	private int ReadUInt31() { }

	private int ReadUInt8() { }

	private void ReadUnicodeText(bool withEndElement, int length) { }

	public void SetInput(Stream stream, IXmlDictionary dictionary, XmlDictionaryReaderQuotas quotas, XmlBinaryReaderSession session, OnXmlDictionaryReaderClose onClose) { }

	private void SkipArrayElements(int count) { }

	private void SkipNodeType() { }

	public override bool TryGetArrayLength(out int count) { }

	public override bool TryGetBase64ContentLength(out int length) { }

	private void VerifyWhitespace() { }

}

