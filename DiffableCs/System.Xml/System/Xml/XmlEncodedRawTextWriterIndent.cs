namespace System.Xml;

internal class XmlEncodedRawTextWriterIndent : XmlEncodedRawTextWriter
{
	protected int indentLevel; //Field offset: 0xC0
	protected bool newLineOnAttributes; //Field offset: 0xC4
	protected string indentChars; //Field offset: 0xC8
	protected bool mixedContent; //Field offset: 0xD0
	private BitStack mixedContentStack; //Field offset: 0xD8
	protected ConformanceLevel conformanceLevel; //Field offset: 0xE0

	public XmlEncodedRawTextWriterIndent(TextWriter writer, XmlWriterSettings settings) { }

	public XmlEncodedRawTextWriterIndent(Stream stream, XmlWriterSettings settings) { }

	private void Init(XmlWriterSettings settings) { }

	internal override void OnRootElement(ConformanceLevel currentConformanceLevel) { }

	internal override void StartElementContent() { }

	public override void WriteBase64(byte[] buffer, int index, int count) { }

	public override void WriteCData(string text) { }

	public override void WriteCharEntity(char ch) { }

	public override void WriteChars(char[] buffer, int index, int count) { }

	public override void WriteComment(string text) { }

	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	internal override void WriteEndElement(string prefix, string localName, string ns) { }

	public override void WriteEntityRef(string name) { }

	internal override void WriteFullEndElement(string prefix, string localName, string ns) { }

	private void WriteIndent() { }

	public override void WriteProcessingInstruction(string target, string text) { }

	public override void WriteRaw(char[] buffer, int index, int count) { }

	public override void WriteRaw(string data) { }

	public override void WriteStartAttribute(string prefix, string localName, string ns) { }

	public override void WriteStartElement(string prefix, string localName, string ns) { }

	public override void WriteString(string text) { }

	public override void WriteSurrogateCharEntity(char lowChar, char highChar) { }

	public override void WriteWhitespace(string ws) { }

}

