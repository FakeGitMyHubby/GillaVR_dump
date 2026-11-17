namespace System.Xml;

internal class XmlBinaryNodeWriter : XmlStreamNodeWriter
{
	private enum ArrayState : int
	{
		None = null,
		Element = null,
		Content = null,
	}

	private IXmlDictionary dictionary; //Field offset: 0x30
	private XmlBinaryWriterSession session; //Field offset: 0x38
	private bool inAttribute; //Field offset: 0x40
	private bool inList; //Field offset: 0x41
	private bool wroteAttributeValue; //Field offset: 0x42
	private AttributeValue attributeValue; //Field offset: 0x48
	private int textNodeOffset; //Field offset: 0x60

	public XmlBinaryNodeWriter() { }

	public override void Close() { }

	protected override void FlushBuffer() { }

	private byte[] GetTextNodeBuffer(int size, out int offset) { }

	public void SetOutput(Stream stream, IXmlDictionary dictionary, XmlBinaryWriterSession session, bool ownsStream) { }

	private bool TryGetKey(XmlDictionaryString s, out int key) { }

	private void UnsafeWriteArray(byte* array, int byteCount) { }

	public void UnsafeWriteArray(XmlBinaryNodeType nodeType, int count, byte* array, byte* arrayMax) { }

	private void UnsafeWriteName(char* chars, int charCount) { }

	private void UnsafeWriteText(char* chars, int charCount) { }

	private void WriteArrayInfo(XmlBinaryNodeType nodeType, int count) { }

	public void WriteArrayNode() { }

	public override void WriteBase64Text(byte[] trailBytes, int trailByteCount, byte[] base64Buffer, int base64Offset, int base64Count) { }

	public override void WriteBoolText(bool value) { }

	public override void WriteCData(string value) { }

	public override void WriteCharEntity(int ch) { }

	public override void WriteComment(string value) { }

	public void WriteDateTimeArray(DateTime[] array, int offset, int count) { }

	public override void WriteDateTimeText(DateTime dt) { }

	public override void WriteDecimalText(decimal d) { }

	public override void WriteDeclaration() { }

	private void WriteDictionaryString(XmlDictionaryString s, int key) { }

	public override void WriteDoubleText(double d) { }

	private void WriteEmptyText() { }

	public override void WriteEndAttribute() { }

	private void WriteEndElement() { }

	public override void WriteEndElement(string prefix, string localName) { }

	public override void WriteEndListText() { }

	public override void WriteEndStartElement(bool isEmpty) { }

	public override void WriteEscapedText(string value) { }

	public override void WriteEscapedText(byte[] chars, int offset, int count) { }

	public override void WriteEscapedText(char[] chars, int offset, int count) { }

	public override void WriteEscapedText(XmlDictionaryString value) { }

	public override void WriteFloatText(float f) { }

	public void WriteGuidArray(Guid[] array, int offset, int count) { }

	public override void WriteGuidText(Guid guid) { }

	public override void WriteInt32Text(int value) { }

	private void WriteInt64(long value) { }

	public override void WriteInt64Text(long value) { }

	public override void WriteListSeparator() { }

	private void WriteMultiByteInt32(int i) { }

	private void WriteName(string s) { }

	private void WriteNode(XmlBinaryNodeType nodeType) { }

	private void WritePrefixNode(XmlBinaryNodeType nodeType, int ch) { }

	public override void WriteQualifiedName(string prefix, XmlDictionaryString localName) { }

	public override void WriteStartAttribute(string prefix, string localName) { }

	public override void WriteStartAttribute(string prefix, XmlDictionaryString localName) { }

	public override void WriteStartElement(string prefix, XmlDictionaryString localName) { }

	public override void WriteStartElement(string prefix, string localName) { }

	public override void WriteStartListText() { }

	public override void WriteText(byte[] chars, int charOffset, int charCount) { }

	public override void WriteText(char[] chars, int offset, int count) { }

	public override void WriteText(XmlDictionaryString value) { }

	public override void WriteText(string value) { }

	private void WriteTextNode(XmlBinaryNodeType nodeType) { }

	private void WriteTextNodeWithInt64(XmlBinaryNodeType nodeType, long value) { }

	private void WriteTextNodeWithLength(XmlBinaryNodeType nodeType, int length) { }

	public void WriteTimeSpanArray(TimeSpan[] array, int offset, int count) { }

	public override void WriteTimeSpanText(TimeSpan value) { }

	public override void WriteUInt64Text(ulong value) { }

	public override void WriteUniqueIdText(UniqueId value) { }

	public override void WriteXmlnsAttribute(string prefix, string ns) { }

	public override void WriteXmlnsAttribute(string prefix, XmlDictionaryString ns) { }

	private void WroteAttributeValue() { }

}

