namespace System.Runtime.Serialization;

internal class XmlSerializableWriter : XmlWriter
{
	private XmlWriter xmlWriter; //Field offset: 0x18
	private int depth; //Field offset: 0x20
	private object obj; //Field offset: 0x28

	public override WriteState WriteState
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

	public XmlSerializableWriter() { }

	internal void BeginWrite(XmlWriter xmlWriter, object obj) { }

	public override void Close() { }

	internal void EndWrite() { }

	public override void Flush() { }

	public override WriteState get_WriteState() { }

	public override string get_XmlLang() { }

	public override XmlSpace get_XmlSpace() { }

	public override string LookupPrefix(string ns) { }

	public override void WriteBase64(byte[] buffer, int index, int count) { }

	public override void WriteBinHex(byte[] buffer, int index, int count) { }

	public override void WriteCData(string text) { }

	public override void WriteCharEntity(char ch) { }

	public override void WriteChars(char[] buffer, int index, int count) { }

	public override void WriteComment(string text) { }

	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	public override void WriteEndAttribute() { }

	public override void WriteEndDocument() { }

	public override void WriteEndElement() { }

	public override void WriteEntityRef(string name) { }

	public override void WriteFullEndElement() { }

	public override void WriteProcessingInstruction(string name, string text) { }

	public override void WriteQualifiedName(string localName, string ns) { }

	public override void WriteRaw(char[] buffer, int index, int count) { }

	public override void WriteRaw(string data) { }

	public override void WriteStartAttribute(string prefix, string localName, string ns) { }

	public override void WriteStartDocument(bool standalone) { }

	public override void WriteStartDocument() { }

	public override void WriteStartElement(string prefix, string localName, string ns) { }

	public override void WriteString(string text) { }

	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	public override void WriteWhitespace(string ws) { }

}

