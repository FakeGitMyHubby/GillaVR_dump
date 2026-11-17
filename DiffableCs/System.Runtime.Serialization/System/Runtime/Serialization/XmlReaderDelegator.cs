namespace System.Runtime.Serialization;

internal class XmlReaderDelegator
{
	protected XmlReader reader; //Field offset: 0x10
	protected XmlDictionaryReader dictionaryReader; //Field offset: 0x18
	protected bool isEndOfEmptyElement; //Field offset: 0x20

	internal int AttributeCount
	{
		 get { } //Length: 48
	}

	internal int Depth
	{
		 get { } //Length: 28
	}

	internal bool EOF
	{
		 get { } //Length: 32
	}

	internal bool IsEmptyElement
	{
		 get { } //Length: 8
	}

	internal int LineNumber
	{
		 get { } //Length: 184
	}

	internal int LinePosition
	{
		 get { } //Length: 184
	}

	public string LocalName
	{
		 get { } //Length: 28
	}

	internal string Name
	{
		 get { } //Length: 28
	}

	internal string NamespaceURI
	{
		 get { } //Length: 28
	}

	public XmlNodeType NodeType
	{
		 get { } //Length: 44
	}

	internal bool Normalized
	{
		 get { } //Length: 264
		 set { } //Length: 280
	}

	internal ExtensionDataReader UnderlyingExtensionDataReader
	{
		 get { } //Length: 124
	}

	internal XmlReader UnderlyingReader
	{
		 get { } //Length: 8
	}

	internal string Value
	{
		 get { } //Length: 28
	}

	internal Type ValueType
	{
		 get { } //Length: 32
	}

	internal WhitespaceHandling WhitespaceHandling
	{
		 get { } //Length: 272
		 set { } //Length: 280
	}

	public XmlReaderDelegator(XmlReader reader) { }

	private void CheckActualArrayLength(int expectedLength, int actualLength, XmlDictionaryString itemName, XmlDictionaryString itemNamespace) { }

	private void CheckExpectedArrayLength(XmlObjectSerializerReadContext context, int arrayLength) { }

	private Exception CreateInvalidPrimitiveTypeException(Type type) { }

	internal int get_AttributeCount() { }

	internal int get_Depth() { }

	internal bool get_EOF() { }

	internal bool get_IsEmptyElement() { }

	internal int get_LineNumber() { }

	internal int get_LinePosition() { }

	public string get_LocalName() { }

	internal string get_Name() { }

	internal string get_NamespaceURI() { }

	public XmlNodeType get_NodeType() { }

	internal bool get_Normalized() { }

	internal ExtensionDataReader get_UnderlyingExtensionDataReader() { }

	internal XmlReader get_UnderlyingReader() { }

	internal string get_Value() { }

	internal Type get_ValueType() { }

	internal WhitespaceHandling get_WhitespaceHandling() { }

	protected int GetArrayLengthQuota(XmlObjectSerializerReadContext context) { }

	internal string GetAttribute(int i) { }

	internal string GetAttribute(string name, string namespaceUri) { }

	internal string GetAttribute(string name) { }

	internal IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope) { }

	internal bool HasLineInfo() { }

	internal int IndexOfLocalName(XmlDictionaryString[] localNames, XmlDictionaryString ns) { }

	internal bool IsLocalName(string localName) { }

	internal bool IsLocalName(XmlDictionaryString localName) { }

	internal bool IsNamespaceUri(XmlDictionaryString ns) { }

	internal bool IsNamespaceURI(string ns) { }

	public bool IsStartElement() { }

	public bool IsStartElement(XmlDictionaryString localname, XmlDictionaryString ns) { }

	internal bool IsStartElement(string localname, string ns) { }

	internal string LookupNamespace(string prefix) { }

	internal bool MoveToAttribute(string name, string ns) { }

	internal void MoveToAttribute(int i) { }

	internal bool MoveToAttribute(string name) { }

	internal XmlNodeType MoveToContent() { }

	internal bool MoveToElement() { }

	internal bool MoveToFirstAttribute() { }

	internal bool MoveToNextAttribute() { }

	private XmlQualifiedName ParseQualifiedName(string str) { }

	internal bool Read() { }

	internal bool ReadAttributeValue() { }

	internal object ReadContentAsAnyType(Type valueType) { }

	internal virtual byte[] ReadContentAsBase64() { }

	internal byte[] ReadContentAsBase64(string str) { }

	internal bool ReadContentAsBoolean() { }

	internal virtual char ReadContentAsChar() { }

	internal virtual DateTime ReadContentAsDateTime() { }

	internal decimal ReadContentAsDecimal() { }

	internal double ReadContentAsDouble() { }

	internal Guid ReadContentAsGuid() { }

	internal int ReadContentAsInt() { }

	internal long ReadContentAsLong() { }

	internal virtual XmlQualifiedName ReadContentAsQName() { }

	internal short ReadContentAsShort() { }

	internal sbyte ReadContentAsSignedByte() { }

	internal float ReadContentAsSingle() { }

	internal string ReadContentAsString() { }

	internal TimeSpan ReadContentAsTimeSpan() { }

	internal byte ReadContentAsUnsignedByte() { }

	internal uint ReadContentAsUnsignedInt() { }

	internal virtual ulong ReadContentAsUnsignedLong() { }

	internal ushort ReadContentAsUnsignedShort() { }

	internal Uri ReadContentAsUri() { }

	public object ReadElementContentAsAnyType(Type valueType) { }

	internal virtual byte[] ReadElementContentAsBase64() { }

	public bool ReadElementContentAsBoolean() { }

	internal virtual char ReadElementContentAsChar() { }

	internal virtual DateTime ReadElementContentAsDateTime() { }

	public decimal ReadElementContentAsDecimal() { }

	public double ReadElementContentAsDouble() { }

	public float ReadElementContentAsFloat() { }

	public Guid ReadElementContentAsGuid() { }

	public int ReadElementContentAsInt() { }

	public long ReadElementContentAsLong() { }

	public XmlQualifiedName ReadElementContentAsQName() { }

	public short ReadElementContentAsShort() { }

	public sbyte ReadElementContentAsSignedByte() { }

	public string ReadElementContentAsString() { }

	public TimeSpan ReadElementContentAsTimeSpan() { }

	public byte ReadElementContentAsUnsignedByte() { }

	public uint ReadElementContentAsUnsignedInt() { }

	internal virtual ulong ReadElementContentAsUnsignedLong() { }

	public ushort ReadElementContentAsUnsignedShort() { }

	public Uri ReadElementContentAsUri() { }

	public void ReadEndElement() { }

	internal IDataNode ReadExtensionData(Type valueType) { }

	internal void set_Normalized(bool value) { }

	internal void set_WhitespaceHandling(WhitespaceHandling value) { }

	internal void Skip() { }

	private void ThrowConversionException(string value, string type) { }

	private void ThrowNotAtElement() { }

	private byte ToByte(int value) { }

	private char ToChar(int value) { }

	private sbyte ToSByte(int value) { }

	private short ToShort(int value) { }

	private ushort ToUInt16(int value) { }

	private uint ToUInt32(long value) { }

	internal bool TryReadBooleanArray(XmlObjectSerializerReadContext context, XmlDictionaryString itemName, XmlDictionaryString itemNamespace, int arrayLength, out bool[] array) { }

	internal bool TryReadDateTimeArray(XmlObjectSerializerReadContext context, XmlDictionaryString itemName, XmlDictionaryString itemNamespace, int arrayLength, out DateTime[] array) { }

	internal bool TryReadDecimalArray(XmlObjectSerializerReadContext context, XmlDictionaryString itemName, XmlDictionaryString itemNamespace, int arrayLength, out decimal[] array) { }

	internal bool TryReadDoubleArray(XmlObjectSerializerReadContext context, XmlDictionaryString itemName, XmlDictionaryString itemNamespace, int arrayLength, out double[] array) { }

	internal bool TryReadInt32Array(XmlObjectSerializerReadContext context, XmlDictionaryString itemName, XmlDictionaryString itemNamespace, int arrayLength, out int[] array) { }

	internal bool TryReadInt64Array(XmlObjectSerializerReadContext context, XmlDictionaryString itemName, XmlDictionaryString itemNamespace, int arrayLength, out long[] array) { }

	internal bool TryReadSingleArray(XmlObjectSerializerReadContext context, XmlDictionaryString itemName, XmlDictionaryString itemNamespace, int arrayLength, out float[] array) { }

}

