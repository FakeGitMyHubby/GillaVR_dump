namespace System.Xml;

internal class HtmlUtf8RawTextWriterIndent : HtmlUtf8RawTextWriter
{
	private int indentLevel; //Field offset: 0xBC
	private int endBlockPos; //Field offset: 0xC0
	private string indentChars; //Field offset: 0xC8
	private bool newLineOnAttributes; //Field offset: 0xD0

	public HtmlUtf8RawTextWriterIndent(Stream stream, XmlWriterSettings settings) { }

	protected override void FlushBuffer() { }

	private void Init(XmlWriterSettings settings) { }

	internal override void StartElementContent() { }

	public override void WriteDocType(string name, string pubid, string sysid, string subset) { }

	internal override void WriteEndElement(string prefix, string localName, string ns) { }

	private void WriteIndent() { }

	public override void WriteStartAttribute(string prefix, string localName, string ns) { }

	public override void WriteStartElement(string prefix, string localName, string ns) { }

}

