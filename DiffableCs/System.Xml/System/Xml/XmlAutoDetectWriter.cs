namespace System.Xml;

internal class XmlAutoDetectWriter : XmlRawWriter
{
	private XmlRawWriter wrapped; //Field offset: 0x28
	private OnRemoveWriter onRemove; //Field offset: 0x30
	private XmlWriterSettings writerSettings; //Field offset: 0x38
	private XmlEventCache eventCache; //Field offset: 0x40
	private TextWriter textWriter; //Field offset: 0x48
	private Stream strm; //Field offset: 0x50

	internal override IXmlNamespaceResolver NamespaceResolver
	{
		 set { } //Length: 80
	}

	internal override bool SupportsNamespaceDeclarationInChunks
	{
		 get { } //Length: 32
	}

	private XmlAutoDetectWriter(XmlWriterSettings writerSettings) { }

	public XmlAutoDetectWriter(TextWriter textWriter, XmlWriterSettings writerSettings) { }

	public XmlAutoDetectWriter(Stream strm, XmlWriterSettings writerSettings) { }

	public override void Close() { }

	private void CreateWrappedWriter(XmlOutputMethod outMethod) { }

	private void EnsureWrappedWriter(XmlOutputMethod outMethod) { }

	public override void Flush() { }

	internal override bool get_SupportsNamespaceDeclarationInChunks() { }

	private static bool IsHtmlTag(string tagName) { }

	internal override void set_NamespaceResolver(IXmlNamespaceResolver value) { }

	internal override void StartElementContent() { }

	private bool TextBlockCreatesWriter(string textBlock) { }

	public override void WriteBase64(byte[] buffer, int index, int count) { }

	public override void WriteBinHex(byte[] buffer, int index, int count) { }

	public override void WriteCData(string text) { }

	public override void WriteCharEntity(char ch) { }

	public override void WriteChars(char[] buffer, int index, int count) { }

	public override void WriteComment(string text) { }

	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	public override void WriteEndAttribute() { }

	internal override void WriteEndElement(string prefix, string localName, string ns) { }

	internal override void WriteEndNamespaceDeclaration() { }

	public override void WriteEntityRef(string name) { }

	internal override void WriteFullEndElement(string prefix, string localName, string ns) { }

	internal override void WriteNamespaceDeclaration(string prefix, string ns) { }

	public override void WriteProcessingInstruction(string name, string text) { }

	public override void WriteRaw(char[] buffer, int index, int count) { }

	public override void WriteRaw(string data) { }

	public override void WriteStartAttribute(string prefix, string localName, string ns) { }

	public override void WriteStartElement(string prefix, string localName, string ns) { }

	internal override void WriteStartNamespaceDeclaration(string prefix) { }

	public override void WriteString(string text) { }

	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	public override void WriteValue(bool value) { }

	public override void WriteValue(long value) { }

	public override void WriteValue(int value) { }

	public override void WriteValue(decimal value) { }

	public override void WriteValue(float value) { }

	public override void WriteValue(double value) { }

	public override void WriteValue(DateTime value) { }

	public override void WriteValue(string value) { }

	public override void WriteValue(object value) { }

	public override void WriteWhitespace(string ws) { }

	internal override void WriteXmlDeclaration(XmlStandalone standalone) { }

	internal override void WriteXmlDeclaration(string xmldecl) { }

}

