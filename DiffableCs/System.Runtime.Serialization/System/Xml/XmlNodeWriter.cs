namespace System.Xml;

internal abstract class XmlNodeWriter
{

	protected XmlNodeWriter() { }

	public abstract void Close() { }

	public abstract void Flush() { }

	public abstract void WriteBase64Text(byte[] trailBuffer, int trailCount, byte[] buffer, int offset, int count) { }

	public abstract void WriteBoolText(bool value) { }

	public abstract void WriteCData(string text) { }

	public abstract void WriteCharEntity(int ch) { }

	public abstract void WriteComment(string text) { }

	public abstract void WriteDateTimeText(DateTime value) { }

	public abstract void WriteDecimalText(decimal value) { }

	public abstract void WriteDeclaration() { }

	public abstract void WriteDoubleText(double value) { }

	public abstract void WriteEndAttribute() { }

	public abstract void WriteEndElement(string prefix, string localName) { }

	public virtual void WriteEndElement(byte[] prefixBuffer, int prefixOffset, int prefixLength, byte[] localNameBuffer, int localNameOffset, int localNameLength) { }

	public abstract void WriteEndListText() { }

	public abstract void WriteEndStartElement(bool isEmpty) { }

	public abstract void WriteEscapedText(byte[] buffer, int offset, int count) { }

	public abstract void WriteEscapedText(XmlDictionaryString value) { }

	public abstract void WriteEscapedText(char[] chars, int offset, int count) { }

	public abstract void WriteEscapedText(string value) { }

	public abstract void WriteFloatText(float value) { }

	public abstract void WriteGuidText(Guid value) { }

	public abstract void WriteInt32Text(int value) { }

	public abstract void WriteInt64Text(long value) { }

	public abstract void WriteListSeparator() { }

	public abstract void WriteQualifiedName(string prefix, XmlDictionaryString localName) { }

	public abstract void WriteStartAttribute(string prefix, XmlDictionaryString localName) { }

	public abstract void WriteStartAttribute(string prefix, string localName) { }

	public virtual void WriteStartAttribute(byte[] prefixBuffer, int prefixOffset, int prefixLength, byte[] localNameBuffer, int localNameOffset, int localNameLength) { }

	public abstract void WriteStartElement(string prefix, XmlDictionaryString localName) { }

	public virtual void WriteStartElement(byte[] prefixBuffer, int prefixOffset, int prefixLength, byte[] localNameBuffer, int localNameOffset, int localNameLength) { }

	public abstract void WriteStartElement(string prefix, string localName) { }

	public abstract void WriteStartListText() { }

	public abstract void WriteText(char[] chars, int offset, int count) { }

	public abstract void WriteText(XmlDictionaryString value) { }

	public abstract void WriteText(byte[] buffer, int offset, int count) { }

	public abstract void WriteText(string value) { }

	public abstract void WriteTimeSpanText(TimeSpan value) { }

	public abstract void WriteUInt64Text(ulong value) { }

	public abstract void WriteUniqueIdText(UniqueId value) { }

	public abstract void WriteXmlnsAttribute(string prefix, XmlDictionaryString ns) { }

	public virtual void WriteXmlnsAttribute(byte[] prefixBuffer, int prefixOffset, int prefixLength, byte[] nsBuffer, int nsOffset, int nsLength) { }

	public abstract void WriteXmlnsAttribute(string prefix, string ns) { }

}

