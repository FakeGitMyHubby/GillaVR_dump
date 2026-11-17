namespace System.Xml;

internal class XmlUTF8NodeWriter : XmlStreamNodeWriter
{
	private static readonly byte[] startDecl; //Field offset: 0x0
	private static readonly byte[] endDecl; //Field offset: 0x8
	private static readonly byte[] utf8Decl; //Field offset: 0x10
	private static readonly byte[] digits; //Field offset: 0x18
	private static readonly bool[] defaultIsEscapedAttributeChar; //Field offset: 0x20
	private static readonly bool[] defaultIsEscapedElementChar; //Field offset: 0x28
	private byte[] entityChars; //Field offset: 0x30
	private bool[] isEscapedAttributeChar; //Field offset: 0x38
	private bool[] isEscapedElementChar; //Field offset: 0x40
	private bool inAttribute; //Field offset: 0x48
	private Encoding encoding; //Field offset: 0x50
	private char[] chars; //Field offset: 0x58

	private static XmlUTF8NodeWriter() { }

	private char[] GetCharBuffer(int charCount) { }

	private byte[] GetCharEntityBuffer() { }

	private void InternalWriteBase64Text(byte[] buffer, int offset, int count) { }

	private int ToBase16(byte[] chars, int offset, uint value) { }

	private void UnsafeWriteEscapedText(char* chars, int count) { }

	public void WriteAmpersandCharEntity() { }

	public void WriteApostropheCharEntity() { }

	public override void WriteBase64Text(byte[] trailBytes, int trailByteCount, byte[] buffer, int offset, int count) { }

	public override void WriteBoolText(bool value) { }

	public override void WriteCData(string text) { }

	public override void WriteCharEntity(int ch) { }

	public override void WriteComment(string text) { }

	public override void WriteDateTimeText(DateTime value) { }

	public override void WriteDecimalText(decimal value) { }

	public override void WriteDeclaration() { }

	public override void WriteDoubleText(double value) { }

	public override void WriteEndAttribute() { }

	private void WriteEndComment() { }

	public override void WriteEndElement(string prefix, string localName) { }

	public override void WriteEndListText() { }

	public override void WriteEndStartElement(bool isEmpty) { }

	public override void WriteEscapedText(byte[] chars, int offset, int count) { }

	public override void WriteEscapedText(string s) { }

	public override void WriteEscapedText(XmlDictionaryString s) { }

	public override void WriteEscapedText(char[] s, int offset, int count) { }

	public override void WriteFloatText(float value) { }

	public void WriteGreaterThanCharEntity() { }

	public override void WriteGuidText(Guid value) { }

	private void WriteHexCharEntity(int ch) { }

	public override void WriteInt32Text(int value) { }

	public override void WriteInt64Text(long value) { }

	public void WriteLessThanCharEntity() { }

	public override void WriteListSeparator() { }

	private void WriteLocalName(string localName) { }

	private void WritePrefix(string prefix) { }

	public override void WriteQualifiedName(string prefix, XmlDictionaryString localName) { }

	public void WriteQuoteCharEntity() { }

	public override void WriteStartAttribute(string prefix, XmlDictionaryString localName) { }

	public override void WriteStartAttribute(string prefix, string localName) { }

	private void WriteStartComment() { }

	public override void WriteStartElement(string prefix, XmlDictionaryString localName) { }

	public override void WriteStartElement(string prefix, string localName) { }

	public override void WriteStartListText() { }

	private void WriteStartXmlnsAttribute() { }

	public override void WriteText(XmlDictionaryString value) { }

	public override void WriteText(char[] chars, int offset, int count) { }

	public override void WriteText(byte[] chars, int offset, int count) { }

	public void WriteText(int ch) { }

	public override void WriteText(string value) { }

	public override void WriteTimeSpanText(TimeSpan value) { }

	public override void WriteUInt64Text(ulong value) { }

	public override void WriteUniqueIdText(UniqueId value) { }

	public override void WriteXmlnsAttribute(string prefix, XmlDictionaryString ns) { }

	public override void WriteXmlnsAttribute(string prefix, string ns) { }

}

