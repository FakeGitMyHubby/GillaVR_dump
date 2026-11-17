namespace System.Xml;

internal class HtmlEncodedRawTextWriterIndent : HtmlEncodedRawTextWriter
{
	private int indentLevel; //Field offset: 0xEC
	private int endBlockPos; //Field offset: 0xF0
	private string indentChars; //Field offset: 0xF8
	private bool newLineOnAttributes; //Field offset: 0x100

	public HtmlEncodedRawTextWriterIndent(TextWriter writer, XmlWriterSettings settings) { }

	public HtmlEncodedRawTextWriterIndent(Stream stream, XmlWriterSettings settings) { }

	protected override void FlushBuffer() { }

	private void Init(XmlWriterSettings settings) { }

	internal override void StartElementContent() { }

	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	internal override void WriteEndElement(string prefix, string localName, string ns) { }

	private void WriteIndent() { }

	public override void WriteStartAttribute(string prefix, string localName, string ns) { }

	public override void WriteStartElement(string prefix, string localName, string ns) { }

}

