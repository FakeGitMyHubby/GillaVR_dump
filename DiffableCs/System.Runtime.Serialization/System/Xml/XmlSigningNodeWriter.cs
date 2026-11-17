namespace System.Xml;

internal class XmlSigningNodeWriter : XmlNodeWriter
{
	private XmlNodeWriter writer; //Field offset: 0x10
	private XmlCanonicalWriter signingWriter; //Field offset: 0x18
	private byte[] chars; //Field offset: 0x20
	private byte[] base64Chars; //Field offset: 0x28
	private bool text; //Field offset: 0x30

	public override void Close() { }

	public override void Flush() { }

	public override void WriteBase64Text(byte[] trailBytes, int trailByteCount, byte[] buffer, int offset, int count) { }

	private void WriteBase64Text(byte[] buffer, int offset, int count) { }

	public override void WriteBoolText(bool value) { }

	public override void WriteCData(string text) { }

	public override void WriteCharEntity(int ch) { }

	public override void WriteComment(string text) { }

	public override void WriteDateTimeText(DateTime value) { }

	public override void WriteDecimalText(decimal value) { }

	public override void WriteDeclaration() { }

	public override void WriteDoubleText(double value) { }

	public override void WriteEndAttribute() { }

	public override void WriteEndElement(string prefix, string localName) { }

	public override void WriteEndListText() { }

	public override void WriteEndStartElement(bool isEmpty) { }

	public override void WriteEscapedText(string value) { }

	public override void WriteEscapedText(char[] chars, int offset, int count) { }

	public override void WriteEscapedText(XmlDictionaryString value) { }

	public override void WriteEscapedText(byte[] chars, int offset, int count) { }

	public override void WriteFloatText(float value) { }

	public override void WriteGuidText(Guid value) { }

	public override void WriteInt32Text(int value) { }

	public override void WriteInt64Text(long value) { }

	public override void WriteListSeparator() { }

	public override void WriteQualifiedName(string prefix, XmlDictionaryString localName) { }

	public override void WriteStartAttribute(string prefix, XmlDictionaryString localName) { }

	public override void WriteStartAttribute(string prefix, string localName) { }

	public override void WriteStartElement(string prefix, XmlDictionaryString localName) { }

	public override void WriteStartElement(string prefix, string localName) { }

	public override void WriteStartListText() { }

	public override void WriteText(byte[] chars, int offset, int count) { }

	public override void WriteText(char[] chars, int offset, int count) { }

	public override void WriteText(XmlDictionaryString value) { }

	public override void WriteText(string value) { }

	public override void WriteTimeSpanText(TimeSpan value) { }

	public override void WriteUInt64Text(ulong value) { }

	public override void WriteUniqueIdText(UniqueId value) { }

	public override void WriteXmlnsAttribute(string prefix, XmlDictionaryString ns) { }

	public override void WriteXmlnsAttribute(string prefix, string ns) { }

}

