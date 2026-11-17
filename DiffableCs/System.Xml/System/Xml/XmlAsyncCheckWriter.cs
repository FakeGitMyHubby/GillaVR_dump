namespace System.Xml;

internal class XmlAsyncCheckWriter : XmlWriter
{
	private readonly XmlWriter coreWriter; //Field offset: 0x18
	private Task lastTask; //Field offset: 0x20

	public override WriteState WriteState
	{
		 get { } //Length: 44
	}

	public override string XmlLang
	{
		 get { } //Length: 44
	}

	public override XmlSpace XmlSpace
	{
		 get { } //Length: 44
	}

	public XmlAsyncCheckWriter(XmlWriter writer) { }

	private void CheckAsync() { }

	public override void Close() { }

	protected override void Dispose(bool disposing) { }

	public override void Flush() { }

	public override WriteState get_WriteState() { }

	public override string get_XmlLang() { }

	public override XmlSpace get_XmlSpace() { }

	public override string LookupPrefix(string ns) { }

	public override void WriteAttributes(XmlReader reader, bool defattr) { }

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

	public override void WriteNode(XmlReader reader, bool defattr) { }

	public override void WriteProcessingInstruction(string name, string text) { }

	public override void WriteQualifiedName(string localName, string ns) { }

	public override void WriteRaw(string data) { }

	public override void WriteRaw(char[] buffer, int index, int count) { }

	public override void WriteStartAttribute(string prefix, string localName, string ns) { }

	public override void WriteStartDocument(bool standalone) { }

	public override void WriteStartDocument() { }

	public override void WriteStartElement(string prefix, string localName, string ns) { }

	public override void WriteString(string text) { }

	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	public override void WriteValue(string value) { }

	public override void WriteValue(bool value) { }

	public override void WriteValue(double value) { }

	public override void WriteValue(float value) { }

	public override void WriteValue(decimal value) { }

	public override void WriteValue(int value) { }

	public override void WriteValue(long value) { }

	public override void WriteValue(object value) { }

	public override void WriteValue(DateTime value) { }

	public override void WriteWhitespace(string ws) { }

}

